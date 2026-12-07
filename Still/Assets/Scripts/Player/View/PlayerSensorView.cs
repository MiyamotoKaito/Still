using System;
using UnityEngine;

namespace Still.Player
{
    ///<summary>
    ///プレイヤーの視線。正面へのRaycastの結果を通知する
    ///</summary>
    public class PlayerSensorView : MonoBehaviour
    {
        ///<summary>調べられる距離で何かに当たった</summary>
        public event Action<RaycastHit> OnHitPlayerDetected;
        ///<summary>見える距離で何かに当たった</summary>
        public event Action<RaycastHit> OnHitDetected;
        ///<summary>調べられる距離に何もない</summary>
        public event Action OnHitPlayerLost;
        ///<summary>見える距離に何もない</summary>
        public event Action OnHitLost;

        ///<summary>カメラに付いている懐中電灯</summary>
        public Light SpotLight => _spotLight != null ? _spotLight : _spotLight = GetComponentInChildren<Light>();

        [SerializeField] private PlayerConfig config;
        [SerializeField] private LayerMask _layerMask;

        private Light _spotLight;
        private Camera _camera;

        ///<summary>
        ///指定した点が「近すぎず遠すぎず画面に映っていて、視線を遮る物も無い」かを調べ、最初に当たった物を返す
        ///</summary>
        public bool TryLookAt(Vector3 point, float maxDistance, out RaycastHit hit)
        {
            hit = default;
            var cam = _camera != null ? _camera : _camera = GetComponent<Camera>();
            var origin = transform.position;

            // 距離はカメラのNear〜Farの中で、さらに設定した最大距離までに絞る
            // 目の高さとゴーストの中心の高さの差で距離が変わらないよう、水平の距離で比べる
            float flatDistance = Vector3.Distance(new Vector3(origin.x, 0f, origin.z), new Vector3(point.x, 0f, point.z));
            if (flatDistance < cam.nearClipPlane || flatDistance > Mathf.Min(cam.farClipPlane, maxDistance)) return false;

            // 距離だけだと背後にいても反応するので、画面内に映っているときだけにする
            var viewport = cam.WorldToViewportPoint(point);
            if (viewport.z <= 0f || viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f) return false;

            // 対象の手前に壁などがあれば、そちらに先に当たる
            // Rayは高さも含めた実際の向き・長さで飛ばす（水平の距離だと上下にずれた相手に届かない）
            var toPoint = point - origin;
            return Physics.Raycast(origin, toPoint.normalized, out hit, toPoint.magnitude,
                                   Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        }

        ///<summary>
        ///指定した点からカメラまでの間に、self（プレイヤー自身）以外の遮る物があるか
        ///</summary>
        public bool IsBlockedFrom(Vector3 point, Transform self)
        {
            // 点がある物体の当たり判定の内側から始まるLinecastは、その物体には当たらない。
            // 壁にめり込んだ相手の中心から逆向きに調べることで、手前側にはみ出した部分越しに見えたことにしない
            if (!Physics.Linecast(point, transform.position, out RaycastHit hit,
                                  Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) return false;
            return !hit.collider.transform.IsChildOf(self);
        }

        private void Update()
        {
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit interactHit, config.InteractiveRayDistance, _layerMask))
                OnHitPlayerDetected?.Invoke(interactHit);
            else
                OnHitPlayerLost?.Invoke();

            // 見える／見えないの判定なので、部屋や調べる範囲のトリガーは無視して実体のあるものだけを見る
            if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, config.RayDistance,
                                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                OnHitDetected?.Invoke(hit);
            else
                OnHitLost?.Invoke();
        }

        private void OnDrawGizmos()
        {
            if (config == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, transform.forward * config.RayDistance);
        }
    }
}
