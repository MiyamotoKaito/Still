using System;
using System.Linq;
using Still.Common;
using UnityEngine;
using VContainer;

namespace Still.Goap
{
    ///<summary>
    ///プレイヤーから最も遠いテレポート地点へ瞬間移動する
    ///</summary>
    [Serializable]
    public class TeleportAction : ActionBase
    {
        private const int FirstFloor = 0;

        [SerializeField, Tooltip("2階以上にいたときは、プレイヤーの階ではなく1階の地点へ移る（捕まえた後に使う）")]
        private bool _goDownstairs;

        private TeleportPoints _teleportPoints;
        private IPlayerAvatar _player;
        private Vector3 _farthestPos;
        private bool _hasDestination;

        ///<summary>
        ///依存を受け取る
        ///</summary>
        [Inject]
        public void InjectDependencies(TeleportPoints teleportPoints, IPlayerAvatar player)
        {
            _teleportPoints = teleportPoints;
            _player = player;
        }

        ///<summary>
        ///移動先があればテレポートして完了
        ///</summary>
        public override bool Perform(IAgentController agent)
        {
            if (!_hasDestination) return true;

            agent.Teleport(_farthestPos);
            return true;
        }

        ///<summary>
        ///移る階の地点のうち、プレイヤーからXZ平面のマンハッタン距離で最も遠い地点を選ぶ
        ///</summary>
        public override void SetTarget(IAgentController agent)
        {
            // 別の階へ飛ぶとプレイヤーとの関わりが切れるので、通常はプレイヤーと同じ階の地点から選ぶ
            int floor = agent.Config.FloorOf(_player.Transform.position);
            if (_goDownstairs && agent.Config.FloorOf(agent.Position) > FirstFloor) floor = FirstFloor;

            var candidates = _teleportPoints.Points.Where(p => agent.Config.FloorOf(p.position) == floor).ToList();
            if (candidates.Count == 0) candidates = _teleportPoints.Points.ToList();

            // 以前はゴーストから遠い地点を選んでいたため、捕まえた後はチェックポイントへ戻ったプレイヤーの近くに出ることがあった
            var player = _player.Transform.position;
            _hasDestination = false;
            float farthest = -1f;
            foreach (var point in candidates)
            {
                var pos = point.position;
                float distance = Mathf.Abs(player.x - pos.x) + Mathf.Abs(player.z - pos.z);
                if (distance <= farthest) continue;

                farthest = distance;
                _farthestPos = pos;
                _hasDestination = true;
            }
        }
    }
}
