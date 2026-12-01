using TMPro;
using UnityEngine;
using UnityEngine.UI;


namespace TowerDefense.Main.UI
{
    public class ShopLockLabel : MonoBehaviour
    {
        private const float Padding = 6f;
        private const float FontSize = 12f;
        private const float OutlineWidth = 0.15f;
        private static readonly Color LabelColor = new Color32(255, 70, 60, 255);
        private static readonly Color BandColor = new Color(0f, 0f, 0f, 0.7f);

        private TextMeshProUGUI label;

        public static ShopLockLabel Create(Transform photo, TMP_Text styleSource)
        {
            GameObject bandObject = new GameObject("LockBand", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            bandObject.transform.SetParent(photo, false);
            bandObject.transform.SetAsLastSibling();

            RectTransform bandRect = (RectTransform)bandObject.transform;
            bandRect.anchorMin = Vector2.zero;
            bandRect.anchorMax = Vector2.one;
            bandRect.offsetMin = Vector2.zero;
            bandRect.offsetMax = Vector2.zero;

            CanvasGroup group = bandObject.GetComponent<CanvasGroup>();
            group.ignoreParentGroups = true;
            group.interactable = false;
            group.blocksRaycasts = false;

            Image band = bandObject.GetComponent<Image>();
            band.color = BandColor;
            band.raycastTarget = false;

            ShopLockLabel lockLabel = bandObject.AddComponent<ShopLockLabel>();
            lockLabel.label = CreateText(bandObject.transform, styleSource);

            bandObject.SetActive(false);
            return lockLabel;
        }

        private static TextMeshProUGUI CreateText(Transform band, TMP_Text styleSource)
        {
            GameObject labelObject = new GameObject("LockLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(band, false);

            RectTransform labelRect = (RectTransform)labelObject.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(Padding, Padding);
            labelRect.offsetMax = new Vector2(-Padding, -Padding);

            TextMeshProUGUI text = labelObject.GetComponent<TextMeshProUGUI>();
            text.font = styleSource.font;
            text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = false;
            text.fontSize = FontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = LabelColor;
            text.raycastTarget = false;
            text.outlineWidth = OutlineWidth;
            text.outlineColor = Color.black;
            return text;
        }

        public void Show(int? unlockWaveNumber)
        {
            label.text = unlockWaveNumber.HasValue ? "Unlocks at wave " + unlockWaveNumber.Value : "Locked";
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
    }
}
