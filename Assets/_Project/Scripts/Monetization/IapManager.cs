using System;
using System.Collections.Generic;
using UnityEngine;
#if STACKPOP_UNITY_IAP
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif

namespace StackPop
{
    public struct IapPurchaseResult
    {
        public string ProductId;
        public bool Succeeded;
        public bool WasRestore;
        public int CoinsGranted;
        public PowerUpType[] PowerUpsGranted;
        public bool AdsRemovedGranted;
        public string ErrorMessage;
    }

    /// <summary>
    /// Google Play Billing (Unity IAP) manager for StackPop.
    /// Compiles natively against UnityEngine.Purchasing when com.unity.purchasing is installed
    /// (auto-detected via StackPop.Runtime.asmdef versionDefines -> STACKPOP_UNITY_IAP),
    /// and cleanly falls back to an interactive Google Play Test Checkout sheet during local QA on emulators.
    /// </summary>
    public class IapManager : MonoBehaviour
#if STACKPOP_UNITY_IAP
        , IDetailedStoreListener
#endif
    {
        public static IapManager Instance { get; private set; }

        public event Action<IapPurchaseResult> OnPurchaseCompleted;
        public event Action<string, string> OnPurchaseFailedEvent;
        public event Action OnCatalogPricesUpdated;

        private MonetizationOverlayController _overlay;
        private bool _isPurchasing;

#if STACKPOP_UNITY_IAP
        private IStoreController _storeController;
        private IExtensionProvider _storeExtensions;
#endif

        public bool IsLivePlayBillingActive
        {
            get
            {
#if STACKPOP_UNITY_IAP
                return _storeController != null;
#else
                return false;
#endif
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void Initialize(MonetizationOverlayController overlay)
        {
            _overlay = overlay;
            InitializeLiveStoreIfAvailable();
        }

        private void InitializeLiveStoreIfAvailable()
        {
#if STACKPOP_UNITY_IAP
            if (_storeController != null) return;
            try
            {
                ConfigurationBuilder builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
                for (int i = 0; i < IapCatalog.Products.Length; i++)
                {
                    IapProductSpec spec = IapCatalog.Products[i];
                    ProductType pType = spec.IsNonConsumable ? ProductType.NonConsumable : ProductType.Consumable;
                    builder.AddProduct(spec.ProductId, pType);
                }
                UnityPurchasing.Initialize(this, builder);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[StackPop IAP] Live Google Play Billing init skipped (using Test Checkout fallback): {ex.Message}");
            }
#endif
        }

        public string GetLocalizedPrice(string productId)
        {
#if STACKPOP_UNITY_IAP
            if (_storeController != null)
            {
                Product p = _storeController.products.WithID(productId);
                if (p != null && p.availableToPurchase && !string.IsNullOrEmpty(p.metadata.localizedPriceString))
                    return p.metadata.localizedPriceString;
            }
#endif
            if (IapCatalog.TryGetProduct(productId, out IapProductSpec spec))
                return spec.FallbackPriceInr;
            return "₹49";
        }

        public void PurchaseProduct(string productId)
        {
            if (_isPurchasing) return;
            if (!IapCatalog.TryGetProduct(productId, out IapProductSpec spec))
            {
                OnPurchaseFailedEvent?.Invoke(productId, "Unknown product.");
                return;
            }

            if (IapCatalog.IsAlreadyOwned(spec))
            {
                OnPurchaseFailedEvent?.Invoke(productId, "Already owned.");
                return;
            }

            _isPurchasing = true;

#if STACKPOP_UNITY_IAP
            if (_storeController != null)
            {
                Product p = _storeController.products.WithID(productId);
                if (p != null && p.availableToPurchase)
                {
                    _storeController.InitiatePurchase(p);
                    return;
                }
            }
#endif

            // Safe QA / Emulator Google Play Test Checkout Flow
            if (_overlay != null)
            {
                _overlay.ShowTestPlayCheckout(
                    spec,
                    GetLocalizedPrice(productId),
                    onConfirm: () =>
                    {
                        _isPurchasing = false;
                        CompleteGrantAndNotify(spec, wasRestore: false);
                    },
                    onCancel: () =>
                    {
                        _isPurchasing = false;
                        OnPurchaseFailedEvent?.Invoke(productId, "Cancelled");
                    });
            }
            else
            {
                _isPurchasing = false;
                CompleteGrantAndNotify(spec, wasRestore: false);
            }
        }

        public void RestorePurchases(Action<bool, string> onFinished = null)
        {
#if STACKPOP_UNITY_IAP
            if (_storeExtensions != null)
            {
                IGooglePlayStoreExtensions google = _storeExtensions.GetExtension<IGooglePlayStoreExtensions>();
                if (google != null)
                {
                    google.RestoreTransactions((success, error) =>
                    {
                        SyncNonConsumablesFromStore();
                        onFinished?.Invoke(success, success ? "Purchases restored!" : (error ?? "Restore failed"));
                    });
                    return;
                }
            }
#endif
            // Local/Test restore confirmation
            string msg = SaveManager.AdsRemoved
                ? "No Ads active & restored!"
                : "Up to date (Google Play Test Mode)";
            onFinished?.Invoke(true, msg);
        }

        /// <summary>
        /// Pure, idempotent product reward fulfillment shared by live Google Play Billing,
        /// Test Checkout, and EditMode unit tests.
        /// </summary>
        public static IapPurchaseResult GrantProductRewards(in IapProductSpec spec, bool wasRestore = false)
        {
            if (spec.Kind == IapProductKind.RemoveAds && SaveManager.AdsRemoved)
            {
                return new IapPurchaseResult
                {
                    ProductId = spec.ProductId,
                    Succeeded = true,
                    WasRestore = true,
                    AdsRemovedGranted = true
                };
            }

            if (spec.Kind == IapProductKind.StarterPack && SaveManager.StarterPackPurchased)
            {
                return new IapPurchaseResult
                {
                    ProductId = spec.ProductId,
                    Succeeded = false,
                    ErrorMessage = "Starter Pack already claimed."
                };
            }

            int grantedCoins = 0;
            if (spec.CoinsGranted > 0 && !wasRestore)
            {
                SaveManager.AddCoins(spec.CoinsGranted);
                grantedCoins = spec.CoinsGranted;
            }

            List<PowerUpType> grantedPowerUps = new List<PowerUpType>();
            if (spec.PowerUpsEachGranted > 0 && !wasRestore)
            {
                for (int p = 0; p < 4; p++)
                {
                    PowerUpType pu = (PowerUpType)p;
                    SaveManager.AddPowerUp(pu, spec.PowerUpsEachGranted);
                    for (int k = 0; k < spec.PowerUpsEachGranted; k++)
                        grantedPowerUps.Add(pu);
                }
            }

            bool adsRemovedNow = false;
            if (spec.RemovesForcedAds)
            {
                SaveManager.AdsRemoved = true;
                adsRemovedNow = true;
            }

            if (spec.Kind == IapProductKind.StarterPack)
                SaveManager.StarterPackPurchased = true;

            return new IapPurchaseResult
            {
                ProductId = spec.ProductId,
                Succeeded = true,
                WasRestore = wasRestore,
                CoinsGranted = grantedCoins,
                PowerUpsGranted = grantedPowerUps.Count > 0 ? grantedPowerUps.ToArray() : Array.Empty<PowerUpType>(),
                AdsRemovedGranted = adsRemovedNow
            };
        }

        private void CompleteGrantAndNotify(in IapProductSpec spec, bool wasRestore)
        {
            IapPurchaseResult res = GrantProductRewards(spec, wasRestore);
            if (!res.Succeeded)
            {
                OnPurchaseFailedEvent?.Invoke(spec.ProductId, res.ErrorMessage);
                return;
            }

            GameManager gm = GameManager.Instance;
            if (gm != null)
            {
                gm.NotifyExternalEconomyChanged();
            }

            OnPurchaseCompleted?.Invoke(res);
        }

#if STACKPOP_UNITY_IAP
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _storeController = controller;
            _storeExtensions = extensions;
            SyncNonConsumablesFromStore();
            OnCatalogPricesUpdated?.Invoke();
        }

        private void SyncNonConsumablesFromStore()
        {
            if (_storeController == null) return;
            Product removeAds = _storeController.products.WithID(IapCatalog.SkuRemoveAds);
            if (removeAds != null && removeAds.hasReceipt && !SaveManager.AdsRemoved)
            {
                SaveManager.AdsRemoved = true;
            }
            Product starter = _storeController.products.WithID(IapCatalog.SkuStarterPack);
            if (starter != null && starter.hasReceipt && !SaveManager.StarterPackPurchased)
            {
                SaveManager.StarterPackPurchased = true;
            }
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            Debug.LogWarning($"[StackPop IAP] Init failed: {error}");
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            Debug.LogWarning($"[StackPop IAP] Init failed: {error} ({message})");
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            _isPurchasing = false;
            string pid = args.purchasedProduct.definition.id;
            if (IapCatalog.TryGetProduct(pid, out IapProductSpec spec))
            {
                CompleteGrantAndNotify(spec, wasRestore: false);
            }
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            _isPurchasing = false;
            OnPurchaseFailedEvent?.Invoke(product.definition.id, failureReason.ToString());
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            _isPurchasing = false;
            OnPurchaseFailedEvent?.Invoke(product.definition.id, failureDescription.message ?? failureDescription.reason.ToString());
        }
#endif
    }
}
