using System;
using Still.Common;
using UnityEngine;
using VContainer;

namespace Still.Goap
{
    ///<summary>
    ///プレイヤーを追いかける
    ///</summary>
    [Serializable]
    public class ChaseAction : ActionBase
    {
        private IAudioService _audio;
        private IPlayerAvatar _player;
        private GhostSensorView _sensor;

        ///<summary>
        ///依存を受け取る
        ///</summary>
        [Inject]
        public void InjectDependencies(IAudioService audio, IPlayerAvatar player, GhostSensorView sensor)
        {
            _audio = audio;
            _player = player;
            _sensor = sensor;
        }

        ///<summary>
        ///見失ったら追跡をやめて通常速度に戻す
        ///</summary>
        public override bool Execute(IAgentController agent)
        {
            if (base.Execute(agent)) return true;

            agent.SetSpeed(agent.Config.GhostMoveSpeed);
            _audio.Stop(agent.AudioSource);
            WorldStates.ModifyState(WorldStateType.IsChasing, 0);
            // 次に見つけたときも、まず見つめるところから始める
            WorldStates.ModifyState(WorldStateType.Noticed, 0);
            return false;
        }

        ///<summary>
        ///プレイヤーに追いつき、間に遮る物が無ければ完了
        ///</summary>
        public override bool Perform(IAgentController agent)
        {
            // 距離だけで判定していたため、廊下から壁越しに部屋の中のプレイヤーを捕まえていた。
            // 到着判定（GhostStopDistance）は移動全般で使うので、捕まえる距離は別に持つ
            bool isClose = Vector3.Distance(agent.Position, _player.Transform.position) < agent.Config.CatchDistance;
            if (isClose && _sensor.HasLineOfSightToPlayer())
            {
                _audio.Stop(agent.AudioSource);
                return true;
            }

            // 開始時の位置ではなく、逃げるプレイヤーの今の位置を追う
            agent.SetMoveDestination(_player.Transform.position);
            return false;
        }

        ///<summary>
        ///プレイヤーをターゲットにしてダッシュする
        ///</summary>
        public override void SetTarget(IAgentController agent)
        {
            _audio.PlaySe("Chase", agent.AudioSource);
            agent.SetTarget(_player.Transform);
            agent.SetSpeed(agent.Config.GhostDashSpeed);
            agent.SetMoveDestination(_player.Transform.position);
        }
    }
}
