using Still.Common;
using UnityEngine;
using VContainer;

namespace Still.Goap
{
    ///<summary>
    ///ゴーストの目。正面へのRaycastでプレイヤーが見えているかだけを返す
    ///</summary>
    public class GhostSensorView : MonoBehaviour
    {
        private IPlayerAvatar _player;
        private Collider _playerCollider;

        ///<summary>
        ///依存を受け取る
        ///</summary>
        [Inject]
        public void Construct(IPlayerAvatar player)
        {
            _player = player;
        }

        ///<summary>
        ///遮蔽物越しではなく、正面にプレイヤーが直接見えているか
        ///</summary>
        public bool CanSeePlayer(float distance)
        {
            // 部屋や調べる範囲のトリガーは視線を遮らないので無視する
            if (!Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distance,
                                 Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false;
            return hit.collider.transform.IsChildOf(_player.Transform);
        }

        ///<summary>
        ///向きに関係なく、プレイヤーとの間に壁などの遮る物が無いか
        ///</summary>
        public bool HasLineOfSightToPlayer()
        {
            var origin = transform.position;
            var toPlayer = PlayerCenter() - origin;
            // 部屋や調べる範囲のトリガーは遮らないので無視する
            if (!Physics.Raycast(origin, toPlayer.normalized, out RaycastHit hit, toPlayer.magnitude + 0.5f,
                                 Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return true;
            return hit.collider.transform.IsChildOf(_player.Transform);
        }

        // 足元を狙うと床に当たるので、プレイヤーの実体の当たり判定の中心を狙う
        private Vector3 PlayerCenter()
        {
            if (_playerCollider == null)
            {
                foreach (var col in _player.Transform.GetComponentsInChildren<Collider>())
                {
                    if (col.isTrigger) continue;
                    _playerCollider = col;
                    break;
                }
            }
            return _playerCollider != null ? _playerCollider.bounds.center : _player.Transform.position + Vector3.up;
        }
    }
}
