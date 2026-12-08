using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///ミッションで解錠されるまで開かないドア（出口・階段室・鍵の掛かった部屋）
    ///</summary>
    public class LockedDoor : DoorView
    {
        ///<summary>ミッションから指定するID</summary>
        public TargetId Id => new TargetId(_doorId);
        ///<summary>開けたときにプレイヤーを移動させる先（階段室用。無ければnull）</summary>
        public Transform WarpDestination => _warpDestination;
        ///<summary>解錠されたときに画面に出すお知らせ（空なら出さない）</summary>
        public string UnlockedMessage => _unlockedMessage;

        [SerializeField, Tooltip("ミッションから指定するID")] private string _doorId = "Exit";
        [SerializeField, Tooltip("施錠中に出す操作ガイド")] private string _lockedLabel = "Locked\nCollect The Key!!";
        [SerializeField, Tooltip("開けたときに移動させる先（階段室用）")] private Transform _warpDestination;
        [SerializeField, Tooltip("解錠されたときに画面に出すお知らせ（同じIDのドアが複数あるときは1つだけに書く）")] private string _unlockedMessage;

        // 表示用の写し。解錠状態の正はMissionModel
        private bool _isLocked = true;

        ///<summary>
        ///施錠状態を表示に反映する
        ///</summary>
        public void SetLocked(bool isLocked)
        {
            _isLocked = isLocked;
        }

        ///<summary>
        ///施錠中は鍵を探すよう促す
        ///</summary>
        public override void ShowUI()
        {
            if (!_isLocked)
            {
                base.ShowUI();
                return;
            }

            _text.gameObject.SetActive(true);
            _text.text = _lockedLabel;
        }
    }
}
