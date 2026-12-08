using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Still.Common;

namespace Still.Player
{
    ///<summary>
    ///ゲームオーバーにして、砂嵐を出してタイトルへ戻す
    ///</summary>
    // SAN値の購読はGameOverPresenterに任せ、ここは命令（砂嵐とモード遷移）だけを持つ
    public sealed class GameOverController : IDisposable
    {
        // ゆっくり暗転すると捕まった感じが出ないので、即座に砂嵐で映像が途切れたように見せる
        private const int NoiseMilliseconds = 1500;

        public GameOverController(IPlayerAvatar avatar, IScreenNoise noise, IStateMachine stateMachine)
        {
            _avatar = avatar;
            _noise = noise;
            _stateMachine = stateMachine;
        }

        private bool _isGameOver;

        private readonly IPlayerAvatar _avatar;
        private readonly IScreenNoise _noise;
        private readonly IStateMachine _stateMachine;
        private readonly CancellationTokenSource _cts = new();

        ///<summary>
        ///ゲームオーバーにする（2回目以降の呼び出しは無視する）
        ///</summary>
        public void GameOver()
        {
            // 演出中にもう一度呼ばれてタイトルへの遷移が重ならないようにする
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
            _noise.Show();
            await UniTask.Delay(NoiseMilliseconds, cancellationToken: ct);
            await _stateMachine.ChangeStateAsync(GameModeType.Title);
        }
    }
}
