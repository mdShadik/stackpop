import type { Metadata } from "next";
import { SITE_CONFIG } from "@/lib/siteConfig";

export const metadata: Metadata = {
  title: `Support & Data Deletion — ${SITE_CONFIG.appName}`,
  description: `Player support, purchase restore help, and data deletion guide for ${SITE_CONFIG.fullTitle}.`,
};

export default function SupportPage() {
  return (
    <article className="mx-auto max-w-3xl px-5 py-12 sm:py-16">
      <div className="rounded-3xl border border-white/10 bg-slate-900/80 p-7 sm:p-10 shadow-xl">
        <span className="inline-block rounded-full bg-emerald-500/20 px-3 py-1 text-xs font-bold uppercase tracking-wider text-emerald-300">
          Player Support
        </span>
        <h1 className="mt-3 text-3xl font-black text-white">
          Support &amp; Data Deletion
        </h1>
        <p className="mt-2 text-sm text-slate-400">
          Need help with {SITE_CONFIG.fullTitle} ({SITE_CONFIG.packageId})?
        </p>

        <div className="mt-8 space-y-6 text-sm leading-relaxed text-slate-300">
          <div className="rounded-2xl border border-sky-500/25 bg-sky-500/10 p-5">
            <h2 className="text-base font-extrabold text-white">
              Direct Developer Support
            </h2>
            <p className="mt-1.5">
              Email us anytime at{" "}
              <a
                href={`mailto:${SITE_CONFIG.supportEmail}`}
                className="font-bold text-sky-300 underline"
              >
                {SITE_CONFIG.supportEmail}
              </a>{" "}
              with your device model and Google Play order ID (GPA.xxxx) if your
              question is about an in-app purchase.
            </p>
          </div>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              How to Restore &ldquo;Remove Ads&rdquo; on a New Device
            </h2>
            <p className="mt-2">
              Make sure you are signed into the same Google Play account you
              used for the original purchase, open{" "}
              <strong>StackPop → Settings</strong> (or{" "}
              <strong>Shop → COINS</strong>), and tap{" "}
              <strong>Restore Purchases</strong>.
            </p>
          </section>

          <section>
            <h2 className="text-lg font-extrabold text-white">
              How to Delete Your Game Data
            </h2>
            <p className="mt-2">
              {SITE_CONFIG.appName} does not require an account and stores all
              gameplay progress strictly on your Android device. To delete all
              game data immediately:
            </p>
            <ol className="mt-2 list-decimal space-y-1.5 pl-5">
              <li>
                Open Android <strong>Settings → Apps → StackPop → Storage</strong>
                .
              </li>
              <li>
                Tap <strong>Clear storage / Clear data</strong> (or uninstall
                StackPop).
              </li>
            </ol>
          </section>
        </div>
      </div>
    </article>
  );
}
