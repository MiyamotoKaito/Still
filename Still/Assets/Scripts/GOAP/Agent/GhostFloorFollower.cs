using System.Linq;
using Still.Common;
using UnityEngine;
using VContainer.Unity;

namespace Still.Goap
{
    ///<summary>
    ///ゴーストを階の間で行き来させる。プレイヤーが2階にいればしばらくして上がり、2階で巡回が長引いたら1階へ戻る
    ///</summary>
    // 階どうしはNavMeshでつながっていないので、歩いて追う代わりにテレポートで移る。
    // 2階に居座ると逃げ場がなく理不尽なので、見つけられなければ一度1階へ引き上げる
    public sealed class GhostFloorFollower : ITickable
    {
        private const int FirstFloor = 0;

        public GhostFloorFollower(IAgentController agent, IPlayerAvatar player, GhostConfig config,
                                  TeleportPoints teleportPoints, GoapExecutor executor, IWorldStates worldStates)
        {
            _agent = agent;
            _player = player;
            _config = config;
            _teleportPoints = teleportPoints;
            _executor = executor;
            _worldStates = worldStates;
        }

        private float _apartSeconds;
        private float _patrolUpstairsSeconds;

        private readonly IAgentController _agent;
        private readonly IPlayerAvatar _player;
        private readonly GhostConfig _config;
        private readonly TeleportPoints _teleportPoints;
        private readonly GoapExecutor _executor;
        private readonly IWorldStates _worldStates;

        ///<summary>
        ///階の違いと2階での巡回時間を数え、超えたら別の階へ移る
        ///</summary>
        public void Tick()
        {
            int playerFloor = _config.FloorOf(_player.Transform.position);
            int ghostFloor = _config.FloorOf(_agent.Position);
            bool isSameFloor = ghostFloor == playerFloor;
            // 別の階のプレイヤーは追っても届かないので、追跡の条件から外せるようにする
            _worldStates.ModifyState(WorldStateType.PlayerOnOtherFloor, isSameFloor ? 0 : 1);

            if (ghostFloor == FirstFloor)
            {
                _patrolUpstairsSeconds = 0f;
                if (TickApart(isSameFloor)) MoveTo(playerFloor);
                return;
            }

            // 2階以上：プレイヤーが別の階へ行ったら、しばらくして1階へ戻る
            if (TickApart(isSameFloor))
            {
                MoveTo(FirstFloor);
                return;
            }

            // 追跡やノックの途中で消えると不自然なので、巡回している間だけ数える
            if (!isSameFloor || _executor.CurrentGoal != _config.PatrolGoal) return;

            _patrolUpstairsSeconds += Time.deltaTime;
            if (_patrolUpstairsSeconds >= _config.PatrolUpstairsSeconds) MoveTo(FirstFloor);
        }

        // 違う階にいる時間を数え、移る時間になったらtrue
        private bool TickApart(bool isSameFloor)
        {
            if (isSameFloor)
            {
                _apartSeconds = 0f;
                return false;
            }

            _apartSeconds += Time.deltaTime;
            return _apartSeconds >= _config.FollowFloorSeconds;
        }

        private void MoveTo(int floor)
        {
            _apartSeconds = 0f;
            _patrolUpstairsSeconds = 0f;

            // 目の前に現れると興ざめなので、その階でプレイヤーから最も遠い地点に出る
            var playerPos = _player.Transform.position;
            var destination = _teleportPoints.Points
                .Where(p => _config.FloorOf(p.position) == floor)
                .OrderByDescending(p => (p.position - playerPos).sqrMagnitude)
                .FirstOrDefault();
            if (destination == null) return;

            _agent.Teleport(destination.position);
            // 前の階で立てた計画（別の階の目的地など）は使えないので立て直させる
            _agent.SetTarget(null);
            _executor.Replan();
        }
    }
}
