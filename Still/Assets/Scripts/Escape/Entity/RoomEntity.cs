using System.Collections.Generic;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///各部屋にプレイヤーがいるか。部屋は番号で指定する
    ///</summary>
    public sealed class RoomEntity
    {
        public RoomEntity(IReadOnlyList<Transform> doors)
        {
            _doors = doors;
            _isInside = new bool[doors.Count];
        }

        ///<summary>部屋の数</summary>
        public int Count => _doors.Count;

        // ゴーストのエージェントは目的地をTransformで追うため、ドアの目印をそのまま持つ
        private readonly IReadOnlyList<Transform> _doors;
        private readonly bool[] _isInside;

        ///<summary>
        ///プレイヤーが中にいるか
        ///</summary>
        public bool IsInside(int index) => _isInside[index];

        ///<summary>
        ///部屋のドア（ゴーストがノックしに来る場所）
        ///</summary>
        public Transform GetDoor(int index) => _doors[index];

        ///<summary>
        ///プレイヤーが中にいるかを変える
        ///</summary>
        public void SetInside(int index, bool isInside) => _isInside[index] = isInside;

        ///<summary>
        ///どこかの部屋にいるか
        ///</summary>
        public bool IsInAnyRoom()
        {
            foreach (var isInside in _isInside)
            {
                if (isInside) return true;
            }
            return false;
        }
    }
}
