using System;
using Still.Common;
using UnityEngine;
using VContainer.Unity;

namespace Still.Player
{
    ///<summary>
    ///視線の先の調べられるオブジェクトにガイドを出し、調べる入力を中継する
    ///</summary>
    public sealed class PlayerSensorPresenter : IInitializable, IDisposable
    {
        public PlayerSensorPresenter(PlayerSensorView sensorView, PlayerView playerView)
        {
            _sensorView = sensorView;
            _playerView = playerView;
        }

        private IInteractable _current;
        private Collider _hitCollider;

        private readonly PlayerSensorView _sensorView;
        private readonly PlayerView _playerView;

        ///<summary>
        ///購読を始める
        ///</summary>
        public void Initialize()
        {
            _playerView.OnInteractEvent += HandleInteract;
            _sensorView.OnHitPlayerDetected += HandleHit;
            _sensorView.OnHitPlayerLost += ClearCurrent;
        }

        ///<summary>
        ///購読をやめる
        ///</summary>
        public void Dispose()
        {
            _playerView.OnInteractEvent -= HandleInteract;
            _sensorView.OnHitPlayerDetected -= HandleHit;
            _sensorView.OnHitPlayerLost -= ClearCurrent;
        }

        private void HandleInteract()
        {
            _current?.Interact();
        }

        private void HandleHit(RaycastHit hit)
        {
            // 毎フレーム呼ばれるので、同じコライダーを見続けている間は操作対象を探し直さない
            if (hit.collider != _hitCollider)
            {
                _hitCollider = hit.collider;
                // 両開きの扉などは子の扉板にもコライダーがあるため、親に付いた操作対象まで辿る
                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                // 別のオブジェクトへ視線が移ったときに前のガイドが残らないようにする
                if (_current != interactable)
                {
                    _current?.HideUI();
                    _current = interactable;
                }
            }

            // ドアの開閉や鍵の解錠で文言が変わるので、ガイドは毎フレーム更新する
            _current?.ShowUI();
        }

        private void ClearCurrent()
        {
            _current?.HideUI();
            _current = null;
            _hitCollider = null;
        }
    }
}
