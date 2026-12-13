using CatAdventure.Core;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CatAdventure.UI
{
    public sealed class MainMenuUI : MonoBehaviour
    {
        public const string ScenePath = "Assets/Scenes/MainMenu.unity";
        private GameSession session;
        private Font font;

        private void Start()
        {
            session = FindAnyObjectByType<GameSession>();
            if (session == null) session = new GameObject("Game Session").AddComponent<GameSession>();
            session.SetState(SessionState.Menu);
            if (!session.HasAudioSettings) session.SetAudioVolumes(.3f, .6f);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = new GameObject("Main Menu Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.transform.SetParent(transform, false);
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            var background = new GameObject("Background", typeof(Image));
            background.transform.SetParent(canvas.transform, false);
            var rect = background.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.sizeDelta = Vector2.zero;
            background.GetComponent<Image>().color = new Color(.08f, .12f, .16f);
            Label(canvas.transform, "CAT ADVENTURE", 235, 48);
            Label(canvas.transform, "Um gatinho laranja procurando o caminho de casa", 175, 24);
            var first = Button(canvas.transform, "Iniciar aventura", 80, () => Begin("Assets/Scenes/Campaign/Level01_Neighborhood.unity"));
            Button(canvas.transform, "Sandbox de mecanicas", 15, () => Begin("Assets/Scenes/Sandbox/Sandbox.unity"));
            Button(canvas.transform, "Musica -", -65, () => SetVolume(true, -.1f), -160);
            Button(canvas.transform, "Musica +", -65, () => SetVolume(true, .1f), 160);
            Button(canvas.transform, "Efeitos -", -125, () => SetVolume(false, -.1f), -160);
            Button(canvas.transform, "Efeitos +", -125, () => SetVolume(false, .1f), 160);
            Label(canvas.transform, "Prototipo tecnico | arte e fases provisorias", -250, 20);
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(transform);
            EventSystem.current.SetSelectedGameObject(first.gameObject);
        }
        private void Begin(string scene)
        {
            session.NewGame();
            SceneManager.LoadSceneAsync(scene);
        }
        private void SetVolume(bool music, float delta)
        {
            session.SetAudioVolumes(music ? session.MusicVolume + delta : session.MusicVolume,
                music ? session.EffectsVolume : session.EffectsVolume + delta);
        }
        private Text Label(Transform parent, string text, float y, int size)
        {
            var item = new GameObject(text, typeof(RectTransform), typeof(Text));
            item.transform.SetParent(parent, false);
            var label = item.GetComponent<Text>(); label.font = font; label.text = text;
            label.fontSize = size; label.alignment = TextAnchor.MiddleCenter; label.raycastTarget = false;
            label.rectTransform.sizeDelta = new Vector2(1000, 60); label.rectTransform.anchoredPosition = new Vector2(0, y);
            return label;
        }
        private Button Button(Transform parent, string text, float y, UnityAction action, float x = 0)
        {
            var item = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
            item.transform.SetParent(parent, false);
            var rect = item.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(290, 48); rect.anchoredPosition = new Vector2(x, y);
            item.GetComponent<Image>().color = new Color(.5f, .25f, .06f);
            Label(item.transform, text, 0, 22).rectTransform.sizeDelta = rect.sizeDelta;
            var button = item.GetComponent<Button>(); button.onClick.AddListener(action); return button;
        }
    }
}
