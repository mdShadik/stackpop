using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace StackPop.Tests.PlayMode
{
    public class StackPopGameplayPlayTests
    {
        [UnityTest]
        public IEnumerator ColorTower_MatchPopsAndMismatchGrowsInRuntime()
        {
            var balance = ScriptableObject.CreateInstance<GameBalanceConfig>();
            var sprites = ScriptableObject.CreateInstance<SpriteLibrary>();

            GameObject go = new GameObject("TestTower");
            ColorTower tower = go.AddComponent<ColorTower>();
            tower.Setup(sprites, balance);
            tower.Spawn(new Vector3(0f, 4f, 0f), Vector2.zero, new[] { DiscColor.Yellow, DiscColor.Red }, 0.5f);

            yield return null;

            Assert.IsTrue(tower.IsAlive);
            Assert.AreEqual(2, tower.Height);

            // Wrong color grows tower to 3 and boosts speed
            var miss = tower.ReceiveShot(DiscColor.Blue, Vector2.up);
            Assert.AreEqual(ShotImpactOutcome.WrongColorGrew, miss.Outcome);
            Assert.AreEqual(3, tower.Height);
            Assert.Greater(tower.SpeedMultiplier, 1f);

            // Pop Blue -> Red -> Yellow to collapse
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, tower.ReceiveShot(DiscColor.Blue, Vector2.up).Outcome);
            Assert.AreEqual(ShotImpactOutcome.PoppedLayer, tower.ReceiveShot(DiscColor.Red, Vector2.up).Outcome);
            Assert.AreEqual(ShotImpactOutcome.CollapsedTower, tower.ReceiveShot(DiscColor.Yellow, Vector2.up).Outcome);
            Assert.IsFalse(tower.IsAlive);

            Object.Destroy(go);
            Object.Destroy(balance);
            Object.Destroy(sprites);
        }

        [UnityTest]
        public IEnumerator TargetingSystem_AutoLocksClosestTowerAndSwitchesOnManualTap()
        {
            var balance = ScriptableObject.CreateInstance<GameBalanceConfig>();
            var sprites = ScriptableObject.CreateInstance<SpriteLibrary>();

            GameObject tsGo = new GameObject("Targeting");
            TargetingSystem ts = tsGo.AddComponent<TargetingSystem>();
            ts.Setup(null);

            GameObject farGo = new GameObject("FarTower");
            ColorTower farTower = farGo.AddComponent<ColorTower>();
            farTower.Setup(sprites, balance);
            farTower.Spawn(new Vector3(0f, 5f, 0f), Vector2.zero, new[] { DiscColor.Red }, 0f);

            GameObject nearGo = new GameObject("NearTower");
            ColorTower nearTower = nearGo.AddComponent<ColorTower>();
            nearTower.Setup(sprites, balance);
            nearTower.Spawn(new Vector3(0f, 2.5f, 0f), Vector2.zero, new[] { DiscColor.Blue }, 0f);

            ts.RegisterTower(farTower);
            ts.RegisterTower(nearTower);

            yield return null;

            Assert.AreEqual(nearTower, ts.ResolveCurrentTarget());

            // Manual tap on farTower locks onto farTower
            ColorTower tapped = ts.TrySelectTowerAtWorldPoint(new Vector2(0f, 5f));
            Assert.AreEqual(farTower, tapped);
            Assert.AreEqual(farTower, ts.ResolveCurrentTarget());

            Object.Destroy(tsGo);
            Object.Destroy(farGo);
            Object.Destroy(nearGo);
            Object.Destroy(balance);
            Object.Destroy(sprites);
        }
    }
}
