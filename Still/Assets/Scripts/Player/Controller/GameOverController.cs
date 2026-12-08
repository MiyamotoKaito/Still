using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Still.Common;

namespace Still.Player
{
    ///<summary>
    ///ゲームオーバーにして、暗転してタイトルへ戻す
    ///</summary>
    // SAN値の購読はGameOverPresenterに任せ、ここは命令（暗転とモード遷移）だけを持つ
    public sealed class GameOverController : IDisposable
    {
        private const float FadeSeconds = 2f;
        private const int WaitAfterFadeMilliseconds = 500;

        public GameOverController(IPlayerAvatar avatar, IScreenFader fader, IStateMachine stateMachine)
        {
            _avatar = avatar;
            _fader = fader;
            _stateMachine = stateMachine;
        }

        private bool _isGameOver;

        private readonly IPlayerAvatar _avatar;
        private readonly IScreenFader _fader;
        private readonly IStateMachine _stateMachine;
        private readonly CancellationTokenSource _cts = new();

        ///<summary>
        ///ゲームオーバーにする（2回目以降の呼び出しは無視する）
        ///</summary>
        public void GameOver()
        {
            // 暗転中にもう一度呼ばれてタイトルへの遷移が重ならないようにする
            if (_isGameOver) return;
            _isGameOver = true;
            GameOverAsync(_cts.Token).Forget();
        }

        ///<summary>
        ///進行中の演出を止める
        ///</summary>
        public void Dispose()
        {
            _cts.Cancel();
            _cts.Dispose();
        }

        private async UniTaskVoid GameOverAsync(CancellationToken ct)
        {
            _avatar.LockInput();
            await _fader.FadeOutAsync(FadeSeconds, ct);
            await UniTask.Delay(WaitAfterFadeMilliseconds, cancellationToken: ct);
            await _stateMachine.ChangeStateAsync(GameModeType.Title);
        }
    }
}
