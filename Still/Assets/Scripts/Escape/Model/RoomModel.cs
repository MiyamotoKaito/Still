using System.Collections.Generic;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///各部屋にプレイヤーがいるか。部屋は番号で指定する
    ///</summary>
    // 画面に出すものが無く購読する側も無いので、通知は持たせず普通の値で持つ
    public sealed class RoomModel
    {
        public RoomModel(IReadOnlyList<Transform> doors)
        {
            _doors = doors;
            _isInside = new bool[doors.Count];
        }

        ///<summary>部屋の数</summary>
        public int Count => _doors.Count;

        // ゴーストのエージェントは目的地をTransformで追うため、ドアの目印をUnityEngineの型のまま例外として持つ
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

        ///<summary>
        ///プレイヤーが中にいるかを変える（Usecaseからだけ呼ぶ）
        ///</summary>
        internal void SetInside(int index, bool isInside) => _isInside[index] = isInside;
    }
}
