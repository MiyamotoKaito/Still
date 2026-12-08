using System;
using R3;

namespace Still.Escape
{
    ///<summary>
    ///ミッションの進み具合の変化を通知する
    ///</summary>
    public sealed class MissionModel : IDisposable
    {
        public MissionModel(MissionEntity entity)
        {
            _stageIndex = new ReactiveProperty<int>(entity.StageIndex);
        }

        ///<summary>いまのステージ番号（全ステージ達成後はステージ数と同じ）</summary>
        public ReadOnlyReactiveProperty<int> StageIndex => _stageIndex;
        ///<summary>進み具合が変わった（チェックリストの更新用）</summary>
        public Observable<Unit> OnProgressChanged => _onProgressChanged;
        ///<summary>開けられるドアが増えた</summary>
        public Observable<TargetId> OnDoorUnlocked => _onDoorUnlocked;
        ///<summary>隠れていた調べる物を出現させる</summary>
        public Observable<TargetId> OnTargetRevealed => _onTargetRevealed;
        ///<summary>調べる物が使われた（調べる物の番号）</summary>
        public Observable<int> OnTargetUsed => _onTargetUsed;

        private readonly ReactiveProperty<int> _stageIndex;
        private readonly Subject<Unit> _onProgressChanged = new();
        private readonly Subject<TargetId> _onDoorUnlocked = new();
        private readonly Subject<TargetId> _onTargetRevealed = new();
        private readonly Subject<int> _onTargetUsed = new();

        ///<summary>
        ///ステージ番号を差し替えて通知する
        ///</summary>
        public void SetStageIndex(int stageIndex) => _stageIndex.Value = stageIndex;

        ///<summary>
        ///進み具合が変わったことを知らせる
        ///</summary>
        public void NotifyProgressChanged() => _onProgressChanged.OnNext(Unit.Default);

        ///<summary>
        ///ドアを開けられるようになったことを知らせる
        ///</summary>
        public void NotifyDoorUnlocked(TargetId door) => _onDoorUnlocked.OnNext(door);

        ///<summary>
        ///隠れていた調べる物の出現を知らせる
        ///</summary>
        public void NotifyTargetRevealed(TargetId target) => _onTargetRevealed.OnNext(target);

        ///<summary>
        ///調べる物が使われたことを知らせる
        ///</summary>
        public void NotifyTargetUsed(int index) => _onTargetUsed.OnNext(index);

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
    }
}
