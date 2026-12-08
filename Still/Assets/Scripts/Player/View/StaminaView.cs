using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Still.Player
{
    ///<summary>
    ///スタミナゲージ（細いバー。満タンのまましばらく経つと薄くなる）
    ///</summary>
    public class StaminaView : MonoBehaviour
    {
        [SerializeField] private RectTransform _fill;
        [SerializeField] private Image _fillImage;
        [SerializeField] private CanvasGroup _group;
        [SerializeField] private Color _normalColor = new(0.92f, 0.92f, 0.88f, 0.9f);
        [SerializeField] private Color _lowColor = new(0.85f, 0.12f, 0.1f, 0.95f);
        [SerializeField, Range(0f, 1f)] private float _lowRatio = 0.25f;
        [SerializeField] private float _hideDelay = 2f;
        [SerializeField, Range(0f, 1f)] private float _idleAlpha = 0.25f;
        [SerializeField, Tooltip("1秒あたりに変わる不透明度")] private float _fadeSpeed = 2f;

        private bool _isFull;
        private Tween _fade;

        ///<summary>
        ///ゲージの残量を割合（0〜1）で表示する
        ///</summary>
        public void UpdateStamina(float ratio)
        {
            ratio = Mathf.Clamp01(ratio);
            if (_fill != null) _fill.anchorMax = new Vector2(ratio, _fill.anchorMax.y);
            if (_fillImage != null) _fillImage.color = ratio <= _lowRatio ? _lowColor : _normalColor;

            // 走っていない間は目立たせないよう、満タンになって少し経ったら薄くする。
            // 値は走っている間ずっと変わるので、満タンになった／減り始めた瞬間だけフェードを作り直す
            bool isFull = ratio >= 1f;
            if (isFull == _isFull && _fade != null) return;

            _isFull = isFull;
            FadeTo(isFull ? _idleAlpha : 1f, isFull ? _hideDelay : 0f);
        }

        private void FadeTo(float alpha, float delay)
        {
            if (_group == null) return;

            _fade?.Kill();
            float duration = Mathf.Abs(_group.alpha - alpha) / _fadeSpeed;
            _fade = DOTween.To(() => _group.alpha, value => _group.alpha = value, alpha, duration)
                .SetDelay(delay)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .SetLink(gameObject);
        }
    }
}
