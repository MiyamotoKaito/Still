using System;
using Still.Common;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///プレイヤーが入ったかを検知する部屋のトリガー
    ///</summary>
    public class Room : MonoBehaviour
    {
        public event Action OnPlayerEntered;
        public event Action OnPlayerExited;

        ///<summary>この部屋のドア（ゴーストがノックしに来る場所）</summary>
        public Transform Door => _door.transform;

        [SerializeField] private GameObject _door;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<IPlayerAvatar>() == null) return;
            OnPlayerEntered?.Invoke();
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.GetComponentInParent<IPlayerAvatar>() == null) return;
            OnPlayerExited?.Invoke();
        }
    }
}
