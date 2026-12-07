using Still.Common;
using VContainer.Unity;

namespace Still.Player
{
    ///<summary>
    ///プレイヤーがゴーストを見たことをワールドステートへ伝える
    ///</summary>
    public sealed class PlayerGhostDetectedPresenter : ITickable
    {
        public PlayerGhostDetectedPresenter(PlayerSensorView sensorView, IWorldStates worldStates, IGhost ghost, PlayerConfig config)
        {
            _sensorView = sensorView;
            _worldStates = worldStates;
            _ghost = ghost;
            _config = config;
        }

        private readonly PlayerSensorView _sensorView;
        private readonly IWorldStates _worldStates;
        private readonly IGhost _ghost;
        private readonly PlayerConfig _config;

        ///<summary>
        ///ゴーストが視界に入っていて、視線を遮る物が無ければ気づかせる
        ///</summary>
        public void Tick()
        {
            // 以前は一度検知すると自前のフラグが立ちっぱなしで、FocusMe達成後に二度と検知できなかった
            if (_worldStates.GetStateValue(WorldStateType.GhostDetected) == 1) return;
            // 以前は画面中央への1本のRayだけで判定していたため、視界の端にいるゴーストには反応しなかった
            if (!_sensorView.TryLookAt(_ghost.SightPoint, _config.GhostSightDistance, out var hit)) return;
            if (hit.collider.GetComponentInParent<IGhost>() != _ghost) return;

            _worldStates.ModifyState(WorldStateType.GhostDetected, 1);
        }
    }
}
