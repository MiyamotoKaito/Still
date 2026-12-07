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
            // 足元を狙うと床に当たるので、体の高さを狙う
            var target = _player.Transform.position + Vector3.up;
            // 部屋や調べる範囲のトリガーは遮らないので無視する
            if (!Physics.Linecast(transform.position, target, out RaycastHit hit,
                                  Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return true;
            return hit.collider.transform.IsChildOf(_player.Transform);
        }
    }
}
