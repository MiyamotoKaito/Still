using System;
using Still.Common;
using TMPro;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///開け閉めできるドア
    ///</summary>
    public class DoorView : MonoBehaviour, IInteractable
    {
        public event Action OnInteracted;

        [SerializeField] protected TextMeshProUGUI _text;

        private Animator _animator;
        // 表示用の写し。開閉状態の正はDoorEntity
        private bool _isOpen;

        ///<summary>
        ///調べる
        ///</summary>
        public void Interact()
        {
            OnInteracted?.Invoke();
        }

        ///<summary>
        ///開閉状態を反映する
        ///</summary>
        public void SetOpen(bool isOpen)
        {
            _isOpen = isOpen;
            // LifetimeScopeの構築がこのAwakeより先に走り、購読時の初回反映が先に届くことがあるので、ここで取得する
            if (_animator == null) _animator = GetComponent<Animator>();
            _animator.SetBool("Open", _isOpen);
        }

        ///<summary>
        ///操作ガイドを表示する
        ///</summary>
        public virtual void ShowUI()
        {
            _text.gameObject.SetActive(true);
            _text.text = _isOpen ? "Close Door" : "Open Door";
        }

        ///<summary>
        ///操作ガイドを隠す
        ///</summary>
        public void HideUI()
        {
            _text.gameObject.SetActive(false);
        }
    }
}
