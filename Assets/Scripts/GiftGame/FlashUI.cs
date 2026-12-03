using UnityEngine;
using UnityEngine.UI;

namespace GiftGame
{
    public class FlashUI : MonoBehaviour
    {
        [SerializeField] private Image flashImage;

        public void StartFlash(float fromAlpha, float duration)
        {
            SetAlpha(fromAlpha);
            flashImage.CrossFadeAlpha(0, duration, true);
        }

        private void SetAlpha(float a)
        {
            var c = flashImage.color;
            c.a = a;
            flashImage.color = c;
        }
    }
}