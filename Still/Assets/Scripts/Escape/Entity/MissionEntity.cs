using System;
using System.Collections.Generic;

namespace Still.Escape
{
    ///<summary>
    ///いまのステージと各目標の進み具合、開けられるドア
    ///</summary>
    public sealed class MissionEntity
    {
        ///<summary>いまのステージ番号（全ステージ達成後はステージ数と同じ）</summary>
        public int StageIndex { get; private set; } = -1;
        ///<summary>いまのステージの目標の進み具合</summary>
        public IReadOnlyList<IObjectiveTracker> Trackers { get; private set; } = Array.Empty<IObjectiveTracker>();

        private readonly HashSet<TargetId> _unlockedDoors = new();
        private readonly HashSet<TargetId> _activeTargets = new();

        ///<summary>
        ///ステージを切り替える
        ///</summary>
        public void SetStage(int stageIndex, IReadOnlyList<IObjectiveTracker> trackers)
        {
            Trackers = trackers;
            StageIndex = stageIndex;
        }

        ///<summary>
        ///ドアを開けられるようにする（新しく開けられるようになったらtrue）
        ///</summary>
        public bool UnlockDoor(TargetId door) => _unlockedDoors.Add(door);

        ///<summary>
        ///ドアを開けられるか
        ///</summary>
        public bool IsDoorUnlocked(TargetId door) => _unlockedDoors.Contains(door);

        ///<summary>
        ///切り替え式の物が動いているかを記録する
        ///</summary>
        public void SetTargetActive(TargetId target, bool isActive)
        {
            if (isActive) _activeTargets.Add(target);
            else _activeTargets.Remove(target);
        }

        ///<summary>
        ///切り替え式の物が動いているか
        ///</summary>
        public bool IsTargetActive(TargetId target) => _activeTargets.Contains(target);
    }
}
