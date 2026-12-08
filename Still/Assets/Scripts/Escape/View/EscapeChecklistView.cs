using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Still.Escape
{
    ///<summary>
    ///画面に出すミッションのチェックリスト（見出し＋目標の行）と、その下に出すお知らせ
    ///</summary>
    public class EscapeChecklistView : MonoBehaviour
    {
        [SerializeField, Tooltip("上から順に見出しと目標を出す行。一番目標の多いミッションの行数分だけ並べておく")]
        private TextMeshProUGUI[] _lines;

        [Header("お知らせ")]
        [SerializeField, Tooltip("チェックリストの行と同じ枠に置いた、矢印型の帯（画像）")] private RectTransform _popup;
        [SerializeField] private TextMeshProUGUI _popupText;
        [SerializeField, Tooltip("最後の行との間隔")] private float _popupMargin = 24f;
        [SerializeField] private float _popupSlideSeconds = 0.35f;
        [SerializeField] private float _popupHoldSeconds = 4f;

        private bool _isPopupPlaying;

        private readonly Queue<string> _popupQueue = new();

        ///<summary>
        ///見出しと目標の行を表示する
        ///</summary>
        public void Show(string title, IReadOnlyList<string> objectives)
        {
            var texts = new List<string>();
            if (!string.IsNullOrEmpty(title)) texts.Add(title);
            texts.AddRange(objectives);

            if (texts.Count > _lines.Length) Debug.LogWarning($"[EscapeChecklistView] 行が足りません（{texts.Count}行必要、{_lines.Length}行）。PlayerCanvasに行を足してください");
            for (int i = 0; i < _lines.Length; i++)
            {
                bool isUsed = i < texts.Count;
                _lines[i].gameObject.SetActive(isUsed);
                if (isUsed) _lines[i].text = texts[i];
            }

            // 出している途中で行の数が変わったら、最後の行の下へ置き直す
            if (_popup.gameObject.activeSelf) PlacePopupY();
        }

        ///<summary>
        ///チェックリストの下に、右端から矢印型のお知らせを滑り込ませてしばらく出す
        ///</summary>
        public void ShowPopup(string message)
        {
            // 階段の解錠と次のミッションのように同時に来ることがあるので、打ち切らずに順番に出す
            _popupQueue.Enqueue(message);
            if (_isPopupPlaying) return;

            PlayNextPopup();
        }

        private void PlayNextPopup()
        {
            if (_popupQueue.Count == 0)
            {
                _isPopupPlaying = false;
                _popup.gameObject.SetActive(false);
                return;
            }

            _isPopupPlaying = true;
            _popupText.text = _popupQueue.Dequeue();

            // 帯の右端は画面の右端まで伸ばし、隠れているときは帯の幅だけ右へずらす
            float shownX = -((RectTransform)_popup.parent).anchoredPosition.x;
            float hiddenX = shownX + _popup.rect.width;
            _popup.anchoredPosition = new Vector2(hiddenX, _popup.anchoredPosition.y);
            PlacePopupY();
            _popup.gameObject.SetActive(true);

            DOTween.Sequence()
                .Append(MoveX(shownX).SetEase(Ease.OutCubic))
                .AppendInterval(_popupHoldSeconds)
                .Append(MoveX(hiddenX).SetEase(Ease.InCubic))
                .OnComplete(PlayNextPopup)
                .SetLink(gameObject);
        }

        private Tween MoveX(float x) => DOTween.To(() => _popup.anchoredPosition.x, value => _popup.anchoredPosition = new Vector2(value, _popup.anchoredPosition.y), x, _popupSlideSeconds);

        private void PlacePopupY()
        {
            _popup.anchoredPosition = new Vector2(_popup.anchoredPosition.x, LowestLineBottom() - _popupMargin);
        }

        private float LowestLineBottom()
        {
            float bottom = 0f;
            foreach (var line in _lines)
            {
                if (!line.gameObject.activeSelf) continue;
                bottom = Mathf.Min(bottom, line.rectTransform.anchoredPosition.y - line.rectTransform.rect.height);
            }
            return bottom;
        }
    }
}
