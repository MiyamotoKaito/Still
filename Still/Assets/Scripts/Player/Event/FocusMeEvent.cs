using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Still.Common;
using UnityEngine;
using VContainer;

namespace Still.Player
{
    ///<summary>
    ///プレイヤーの視線をゴーストに釘付けにしてズームする
    ///</summary>
    [Serializable]
    public class FocusMeEvent : IEvent
    {
        ///<summary>演出が終わったか</summary>
        public bool IsFinished => _isFinished;

        [SerializeField] private float _focusDuration;
        [SerializeField] private float _focusFOV;
        [SerializeField, Range(0, 4), Tooltip("この恐怖レベル以上（SAN値60%以下=2）で見つけたときはズームしない")]
        private int _noZoomFearLevel = 2;

        private FieldOfViewUsecase _fov;
        private PlayerStatusModel _status;
        private IPlayerAvatar _player;
        private CameraView _cameraView;
        private bool _isFinished;
        private CancellationTokenSource _playCts;

        ///<summary>
        ///依存を受け取る
        ///</summary>
        [Inject]
        public void Construct(FieldOfViewUsecase fov, PlayerStatusModel status, IPlayerAvatar player, CameraView cameraView)
        {
            _fov = fov;
            _status = status;
            _player = player;
            _cameraView = cameraView;
        }

        ///<summary>
        ///演出を開始する
        ///</summary>
        public void Play()
        {
            // 以前は2回目以降も完了フラグが立ったままで、演出が即終了扱いになっていた
            _isFinished = false;
            // 前の演出が残っていると両方が視野角を書き換え、ズームしたまま戻らなくなる
            _playCts?.Cancel();
            _playCts?.Dispose();
            _playCts = CancellationTokenSource.CreateLinkedTokenSource(_cameraView.destroyCancellationToken);
            // 見つけた瞬間のSAN値で決める（演出中にSAN値が減ってもズームの有無は変えない）
            bool isZoom = _status.San.CurrentValue.ToFearLevel() < _noZoomFearLevel;
            PlayAsync(isZoom, _playCts.Token).Forget();
        }

        private async UniTaskVoid PlayAsync(bool isZoom, CancellationToken ct)
        {
            _cameraView.SetLookInputEnabled(false);
            _player.LockInput();

            float end = Time.time + _focusDuration;
            while (Time.time < end)
            {
                // ダッシュ解除などで視野角の補間が走っても上書きされないよう、毎フレームかけ直す
                if (isZoom) _fov.SetFov(_focusFOV);
                await UniTask.Yield(ct);
            }
            // 開始時の値はダッシュ中や前の演出の途中の値のことがあるので、常に既定の視野角へ戻す
            if (isZoom) _fov.SetFov(_fov.DefaultFov);

            _player.UnlockInput();
            _cameraView.SetLookInputEnabled(true);
            _isFinished = true;
        }
    }
}
