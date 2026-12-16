using System;

namespace StackPop
{
    public enum MissionGoalType
    {
        PopLayers,
        CollapseTowers,
        ReachCombo,
        TriggerFever,
        DefeatBoss,
        ReachWave,
        TriggerBombChain
    }

    public readonly struct MissionDefinition
    {
        public readonly string Title;
        public readonly MissionGoalType GoalType;
        public readonly int TargetValue;
        public readonly int CoinReward;

        public MissionDefinition(string title, MissionGoalType goalType, int targetValue, int coinReward)
        {
            Title = title;
            GoalType = goalType;
            TargetValue = targetValue;
            CoinReward = coinReward;
        }
    }

    /// <summary>
    /// Pure C# progressive mission tracker rewarding Pop Coins on milestone completion.
    /// </summary>
    public sealed class MissionManager
    {
        public static readonly MissionDefinition[] MissionCycle =
        {
            new MissionDefinition("Pop 25 Layers", MissionGoalType.PopLayers, 25, 15),
            new MissionDefinition("Reach x8 Combo", MissionGoalType.ReachCombo, 8, 20),
            new MissionDefinition("Collapse 8 Towers", MissionGoalType.CollapseTowers, 8, 20),
            new MissionDefinition("Trigger a Fever Burst", MissionGoalType.TriggerFever, 1, 25),
            new MissionDefinition("Defeat a Giant Boss", MissionGoalType.DefeatBoss, 1, 30),
            new MissionDefinition("Detonate 2 Bomb Layers", MissionGoalType.TriggerBombChain, 2, 30),
            new MissionDefinition("Reach Wave 5", MissionGoalType.ReachWave, 5, 35),
            new MissionDefinition("Reach x15 Combo", MissionGoalType.ReachCombo, 15, 40),
            new MissionDefinition("Pop 75 Layers", MissionGoalType.PopLayers, 75, 40),
            new MissionDefinition("Collapse 20 Towers", MissionGoalType.CollapseTowers, 20, 45)
        };

        public int CurrentIndex { get; private set; }
        public int CurrentProgress { get; private set; }

        public MissionDefinition CurrentMission => MissionCycle[CurrentIndex % MissionCycle.Length];

        public event Action<MissionDefinition, int> OnMissionCompleted;
        public event Action<MissionDefinition, int> OnMissionProgressChanged;

        public MissionManager(int initialIndex = 0, int initialProgress = 0)
        {
            CurrentIndex = Math.Max(0, initialIndex);
            CurrentProgress = Math.Max(0, initialProgress);
        }

        public void ReportAdditiveProgress(MissionGoalType type, int delta)
        {
            if (delta <= 0) return;
            MissionDefinition m = CurrentMission;
            if (m.GoalType != type) return;

            CurrentProgress += delta;
            CheckCompletion();
        }

        public void ReportPeakValue(MissionGoalType type, int value)
        {
            MissionDefinition m = CurrentMission;
            if (m.GoalType != type) return;

            if (value > CurrentProgress)
            {
                CurrentProgress = value;
                CheckCompletion();
            }
        }

        private void CheckCompletion()
        {
            MissionDefinition m = CurrentMission;
            if (CurrentProgress >= m.TargetValue)
            {
                CurrentIndex++;
                CurrentProgress = 0;
                OnMissionCompleted?.Invoke(m, m.CoinReward);
                OnMissionProgressChanged?.Invoke(CurrentMission, CurrentProgress);
            }
            else
            {
                OnMissionProgressChanged?.Invoke(m, CurrentProgress);
            }
        }
    }
}
