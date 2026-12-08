using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Still.Player
{
    ///<summary>
    ///ビデオカメラの録画表示（点滅する赤丸とタイムコード）
    ///</summary>
    public class RecIndicatorView : MonoBehaviour
    {
        [SerializeField] private Graphic _dot;
        [SerializeField] private TextMeshProUGUI _timecode;
        [SerializeField] private float _blinkInterval = 0.6f;

        // 毎フレーム描き直さず、点滅は間隔ごと、タイムコードは1秒ごとにだけ書き換える
        private void Start()
        {
            if (_dot != null)
            {
                DOTween.Sequence()
                    .AppendInterval(_blinkInterval)
                    .AppendCallback(() => _dot.enabled = !_dot.enabled)
                    .SetLoops(-1)
                    .SetUpdate(true)
                    .SetLink(gameObject);
            }

            if (_timecode != null)
            {
                DOTween.Sequence()
                    .AppendCallback(UpdateTimecode)
                    .AppendInterval(1f)
                    .SetLoops(-1)
                    .SetLink(gameObject);
            }
        }

        private void UpdateTimecode()
        {
            int seconds = Mathf.RoundToInt(Time.timeSinceLevelLoad);
            _timecode.text = $"{seconds / 3600:00}:{seconds / 60 % 60:00}:{seconds % 60:00}";
        }
    }
}
