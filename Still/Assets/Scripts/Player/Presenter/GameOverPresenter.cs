using System;
using R3;
using VContainer.Unity;

namespace Still.Player
{
    ///<summary>
    ///SAN値が尽きたことをControllerへ伝える
    ///</summary>
    public sealed class GameOverPresenter : IInitializable, IDisposable
    {
        public GameOverPresenter(PlayerStatusModel status, GameOverController controller)
        {
            _status = status;
            _controller = controller;
        }

        private IDisposable _subscription;

        private readonly PlayerStatusModel _status;
        private readonly GameOverController _controller;

        ///<summary>
        ///SAN値の購読を始める
        ///</summary>
        public void Initialize()
        {
            _subscription = _status.San
                .Where(san => san.IsDepleted)
                .Take(1)
                .Subscribe(_ => _controller.GameOver());
        }

        ///<summary>
        ///購読をやめる
        ///</summary>
        public void Dispose() => _subscription?.Dispose();
    }
}
