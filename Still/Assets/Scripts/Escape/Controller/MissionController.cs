using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Still.Common;
using UnityEngine;
using VContainer.Unity;

namespace Still.Escape
{
    ///<summary>
    ///調べる物と鍵付きドアの操作を受けてUsecaseを呼び、脱出や階移動の演出とモード遷移を命令する
    ///</summary>
    public sealed class MissionController : IStartable, IDisposable
    {
        private const float EscapeFadeSeconds = 2f;
        private const float EndingRevealSeconds = 0.5f;
        private const float TravelFadeSeconds = 0.6f;

        public MissionController(MissionUsecase usecase, DoorUsecase doors, IPlayerAvatar player, IScreenFader fader,
                                 IStateMachine stateMachine, IGhostAi ghost, EndingView ending, IAudioService audio)
        {
            _usecase = usecase;
            _doors = doors;
            _player = player;
            _fader = fader;
            _stateMachine = stateMachine;
            _ghost = ghost;
            _ending = ending;
            _audio = audio;
        }

        private readonly MissionUsecase _usecase;
        private readonly DoorUsecase _doors;
        private readonly IPlayerAvatar _player;
        private readonly IScreenFader _fader;
        private readonly IStateMachine _stateMachine;
        private readonly IGhostAi _ghost;
        private readonly EndingView _ending;
        private readonly IAudioService _audio;
        private readonly CancellationTokenSource _cts = new();

        ///<summary>
        ///開始位置を最初のチェックポイントにしてミッションを始める
        ///</summary>
        public void Start()
        {
            _usecase.SaveCheckpoint(_player.Transform.position);
            _usecase.Begin();
        }

        ///<summary>
        ///進行中の演出を止める
        ///</summary>
        public void Dispose()
        {
            _cts.Cancel();
            _cts.Dispose();
        }

        ///<summary>
        ///調べる物を調べる。目標が進んだらその場をチェックポイントにする
        ///</summary>
        public void InteractTarget(int index)
        {
            var outcome = _usecase.InteractTarget(index);
            if (outcome == InteractOutcomeType.Progressed) _usecase.SaveCheckpoint(_player.Transform.position);
        }

        ///<summary>
        ///鍵付きドアを調べる。開けられれば、移動先があれば階を移り、出口なら脱出する
        ///</summary>
        public void InteractLockedDoor(int doorIndex, TargetId id, Transform warpDestination)
        {
            if (!_usecase.IsDoorUnlocked(id))
            {
                _audio.PlaySe("KeyLocked");
                return;
            }

            _audio.PlaySe("DoorOpen");
            if (warpDestination != null)
            {
                TravelAsync(warpDestination.position, _cts.Token).Forget();
                return;
            }

            _doors.Toggle(doorIndex);
            if (_usecase.IsExit(id)) EscapeAsync(_cts.Token).Forget();
        }

        // 暗転してエンディングを流し、タイトルへ戻る
        private async UniTaskVoid EscapeAsync(CancellationToken ct)
        {
            _player.LockInput();
            // エンディング中に捕まってチェックポイントへ戻されないよう、ゴーストを止めておく
            _ghost.Stop();
            await _fader.FadeOutAsync(EscapeFadeSeconds, ct);

            // エンディングは黒い画面から始まるので、暗転を解いても見た目は黒のまま切り替わる
            var ending = _ending.PlayAsync(ct);
            await _fader.FadeInAsync(EndingRevealSeconds, ct);
            await ending;

            // エンディングの最後の黒画面のまま、タイトルへ切り替わるまで暗転で覆っておく
            _fader.SetBlack();
            await _stateMachine.ChangeStateAsync(GameModeType.Title);
        }

        // 暗転して別の階へ移動する
        private async UniTaskVoid TravelAsync(Vector3 destination, CancellationToken ct)
        {
            _player.LockInput();
            await _fader.FadeOutAsync(TravelFadeSeconds, ct);
            _player.Warp(destination);
            await _fader.FadeInAsync(TravelFadeSeconds, ct);
            _player.UnlockInput();
        }
    }
}
