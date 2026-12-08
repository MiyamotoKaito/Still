using System;
using System.Collections.Generic;

namespace Still.Escape
{
    ///<summary>
    ///調べる物1つ分の、ゲーム中に変わらない情報
    ///</summary>
    public sealed class MissionTargetSpec
    {
        public MissionTargetSpec(TargetId id, bool isConsumable, bool isToggle)
        {
            Id = id;
            IsConsumable = isConsumable;
            IsToggle = isToggle;
        }

        ///<summary>ミッションから指定するID</summary>
        public TargetId Id { get; }
        ///<summary>一度使うと調べられなくなるか</summary>
        public bool IsConsumable { get; }
        ///<summary>使うたびにON/OFFが切り替わるか</summary>
        public bool IsToggle { get; }
    }

    ///<summary>
    ///いまのステージと各目標の進み具合、開けられるドア、調べる物の使用状態
    ///</summary>
    public sealed class MissionEntity
    {
        public MissionEntity(IReadOnlyList<MissionTargetSpec> targets)
        {
            _targets = targets;
            _isUsed = new bool[targets.Count];
            _isActive = new bool[targets.Count];
        }

        ///<summary>いまのステージ番号（全ステージ達成後はステージ数と同じ）</summary>
        public int StageIndex { get; private set; } = -1;
        ///<summary>いまのステージの目標の進み具合</summary>
        public IReadOnlyList<IObjectiveTracker> Trackers { get; private set; } = Array.Empty<IObjectiveTracker>();
        ///<summary>調べる物の数</summary>
        public int TargetCount => _targets.Count;

        private readonly IReadOnlyList<MissionTargetSpec> _targets;
        private readonly bool[] _isUsed;
        private readonly bool[] _isActive;
        private readonly HashSet<TargetId> _unlockedDoors = new();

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
        ///調べる物の変わらない情報
        ///</summary>
        public MissionTargetSpec GetTarget(int index) => _targets[index];

        ///<summary>
        ///調べる物を使ったか
        ///</summary>
        public bool IsUsed(int index) => _isUsed[index];

        ///<summary>
        ///調べる物が使用中か（切り替え式なら現在の状態）
        ///</summary>
        public bool IsActive(int index) => _isActive[index];

        ///<summary>
        ///調べる物を使う（切り替え式ならON/OFFを切り替える）
        ///</summary>
        public void UseTarget(int index)
        {
            _isUsed[index] = true;
            _isActive[index] = !_targets[index].IsToggle || !_isActive[index];
        }

        ///<summary>
        ///切り替え式の物（蓄音機など）が動いているか
        ///</summary>
        public bool IsToggleTargetActive(TargetId target)
        {
            for (int i = 0; i < _targets.Count; i++)
            {
                if (_targets[i].IsToggle && _targets[i].Id == target && _isActive[i]) return true;
            }
            return false;
        }
    }
}
