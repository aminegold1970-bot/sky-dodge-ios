using UnityEngine;
using UnityEngine.UI;

namespace SkyDodge
{
    // Runtime-built uGUI overlay: score, lives, title card and game-over card.
    public sealed class GameHud : MonoBehaviour
    {
        Canvas canvas;
        Text scoreText;
        Text livesText;
        Text titleText;
        Text overTitle;
        Text overDetail;
        Image dimmer;
        Font font;

        public void Build()
        {
            font = LoadFont();

            var go = new GameObject("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.matchWidthOrHeight = 0.5f;

            dimmer = MakeImage("Dimmer", new Color(0.02f, 0.03f, 0.10f, 0.82f),
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            scoreText = MakeText("Score", 46, TextAnchor.UpperLeft,
                new Vector2(0, 1), new Vector2(0, 1), new Vector2(58, -52), Color.white);
            livesText = MakeText("Lives", 46, TextAnchor.UpperRight,
                new Vector2(1, 1), new Vector2(1, 1), new Vector2(-58, -52), new Color(1f, 0.72f, 0.78f));

            titleText = MakeText("Title", 62, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 120), Color.white);
            titleText.text = "SKY DODGE\n\nDrag to move\nDodge the red meteors\nCollect gold gems\n\nTAP TO PLAY";

            overTitle = MakeText("OverTitle", 78, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 90), new Color(1f, 0.42f, 0.42f));
            overTitle.text = "GAME OVER";
            overDetail = MakeText("OverDetail", 46, TextAnchor.MiddleCenter,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -60), Color.white);

            SetTitle(true);
            SetGameOver(false, 0, 0);
        }

        public void SetScore(int value) { if (scoreText != null) scoreText.text = "SCORE  " + value; }
        public void SetLives(int value) { if (livesText != null) livesText.text = new string('♥', Mathf.Max(0, value)); }

        public void SetTitle(bool visible)
        {
            if (titleText != null) titleText.gameObject.SetActive(visible);
            if (dimmer != null && !overTitle.gameObject.activeSelf) dimmer.gameObject.SetActive(visible);
        }

        public void SetGameOver(bool visible, int score, int best)
        {
            if (overTitle != null) overTitle.gameObject.SetActive(visible);
            if (overDetail != null)
            {
                overDetail.gameObject.SetActive(visible);
                overDetail.text = "SCORE  " + score + "\nBEST  " + best + "\n\nTAP TO RESTART";
            }
            if (dimmer != null) dimmer.gameObject.SetActive(visible);
        }

        Image MakeImage(string name, Color color, Vector2 min, Vector2 max, Vector2 pos, Vector2 size)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(canvas.transform, false);
            var image = obj.GetComponent<Image>();
            image.color = color;
            var rt = image.rectTransform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return image;
        }

        Text MakeText(string name, int size, TextAnchor alignment, Vector2 min, Vector2 max, Vector2 pos, Color color)
        {
            var obj = new GameObject(name, typeof(RectTransform), typeof(Text));
            obj.transform.SetParent(canvas.transform, false);
            var text = obj.GetComponent<Text>();
            text.font = font;
            text.fontSize = size;
            text.alignment = alignment;
            text.color = color;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            var rt = text.rectTransform;
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(920, 420);
            return text;
        }

        static Font LoadFont()
        {
            try
            {
                var f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                if (f != null) return f;
            }
            catch { }
            try
            {
                var f = Resources.GetBuiltinResource<Font>("Arial.ttf");
                if (f != null) return f;
            }
            catch { }
            return null;
        }
    }
}
