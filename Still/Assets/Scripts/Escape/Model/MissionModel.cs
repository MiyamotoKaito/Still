using System;
using System.Collections.Generic;
using R3;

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
    ///ミッションの状態（いまのステージと目標の進み具合、開けられるドア、調べる物の使用状態）と、その変化の通知
    ///</summary>
    public sealed class MissionModel : IDisposable
    {
        public MissionModel(IReadOnlyList<MissionTargetSpec> targets)
        {
            _targets = targets;
            _isUsed = new bool[targets.Count];
            _isActive = new bool[targets.Count];
        }

        ///<summary>いまのステージ番号（全ステージ達成後はステージ数と同じ）</summary>
        public ReadOnlyReactiveProperty<int> StageIndex => _stageIndex;
        ///<summary>いまのステージの目標の進み具合</summary>
        public IReadOnlyList<IObjectiveTracker> Trackers => _trackers;
        ///<summary>調べる物の数</summary>
        public int TargetCount => _targets.Count;
        ///<summary>進み具合が変わった（チェックリストの更新用）</summary>
        public Observable<Unit> OnProgressChanged => _onProgressChanged;
        ///<summary>開けられるドアが増えた</summary>
        public Observable<TargetId> OnDoorUnlocked => _onDoorUnlocked;
        ///<summary>隠れていた調べる物を出現させる</summary>
        public Observable<TargetId> OnTargetRevealed => _onTargetRevealed;
        ///<summary>調べる物が使われた（調べる物の番号）</summary>
        public Observable<int> OnTargetUsed => _onTargetUsed;

        // 目標の進み具合はTracker自身が数えるので、通知は進み具合の変化（OnProgressChanged）でまとめて出す
        private IReadOnlyList<IObjectiveTracker> _trackers = Array.Empty<IObjectiveTracker>();

        private readonly IReadOnlyList<MissionTargetSpec> _targets;
        private readonly bool[] _isUsed;
        private readonly bool[] _isActive;
        private readonly HashSet<TargetId> _unlockedDoors = new();
        private readonly ReactiveProperty<int> _stageIndex = new(-1);
        private readonly Subject<Unit> _onProgressChanged = new();
        private readonly Subject<TargetId> _onDoorUnlocked = new();
        private readonly Subject<TargetId> _onTargetRevealed = new();
        private readonly Subject<int> _onTargetUsed = new();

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

        ///<summary>
        ///破棄する
        ///</summary>
        public void Dispose()
        {
            _stageIndex.Dispose();
            _onProgressChanged.Dispose();
            _onDoorUnlocked.Dispose();
            _onTargetRevealed.Dispose();
            _onTargetUsed.Dispose();
        }

        ///<summary>
        ///ステージを切り替えて通知する（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void SetStage(int stageIndex, IReadOnlyList<IObjectiveTracker> trackers)
        {
            _trackers = trackers;
            _stageIndex.Value = stageIndex;
            NotifyProgressChanged();
        }

        ///<summary>
        ///目標の進み具合が変わったことを知らせる（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void NotifyProgressChanged() => _onProgressChanged.OnNext(Unit.Default);

        ///<summary>
        ///ドアを開けられるようにする（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void UnlockDoor(TargetId door)
        {
            if (_unlockedDoors.Add(door)) _onDoorUnlocked.OnNext(door);
        }

        ///<summary>
        ///隠れていた調べる物の出現を知らせる（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void RevealTarget(TargetId target) => _onTargetRevealed.OnNext(target);

        ///<summary>
        ///調べる物を使う。切り替え式ならON/OFFを切り替える（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void UseTarget(int index)
        {
            _isUsed[index] = true;
            _isActive[index] = !_targets[index].IsToggle || !_isActive[index];
            _onTargetUsed.OnNext(index);
        }
    }
}
