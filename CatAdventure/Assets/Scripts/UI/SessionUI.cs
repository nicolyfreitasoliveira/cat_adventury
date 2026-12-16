using CatAdventure.Core;
using CatAdventure.Levels;
using CatAdventure.Player;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace CatAdventure.UI
{
    // Neutral runtime UI factory: no dependency on final fonts, art or narrative.
    public sealed class SessionUI : MonoBehaviour
    {
        [SerializeField] private LevelFlowController flow;
        [SerializeField] private GameAudio audioService;
        private GameSession session;
        private GameObject panel;
        private Text title, volumes;
        private Button start, resume, restart, menu;
        private Font font;
        private SessionState? lastState;
        private PauseMenuView pauseView;

        private void Start()
        {
            session = flow.Session;
            audioService.BindSession(session);
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvasObject = new GameObject("Cat Adventure Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(transform, false);
            canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            var hud = Label(canvasObject.transform, "HUD", new Vector2(0, 315), new Vector2(1200, 50), 28);
            // Keep life icons inside the viewport even in a short, wide Game View.
            var hudRect = hud.rectTransform;
            hudRect.anchorMin = new Vector2(0, 1);
            hudRect.anchorMax = Vector2.one;
            hudRect.sizeDelta = new Vector2(-40, 60);
            hudRect.anchoredPosition = new Vector2(0, -35);
            gameObject.AddComponent<HUDPresenter>().Bind(session, hud, flow.Objective, flow.LevelTitle, flow.Energy);
            Label(canvasObject.transform, "A/D: mover | Shift: correr | Espaco: pular | S: descer da plataforma | W/S: escalar | Esc: pausa",
                new Vector2(0, -330), new Vector2(1230, 40), 20);
            panel = new GameObject("Session Panel", typeof(RectTransform), typeof(Image));
            Place(panel, canvasObject.transform, Vector2.zero, new Vector2(650, 580));
            panel.GetComponent<Image>().color = new Color(0.15f, 0.08f, 0.10f, 0.97f);
            panel.AddComponent<Outline>().effectColor = new Color(0.73f, 0.52f, 0.24f);
            title = Label(panel.transform, "Sandbox tecnica", new Vector2(0, 230), new Vector2(620, 65), 32);
            title.resizeTextForBestFit = true; title.resizeTextMinSize = 18; title.resizeTextMaxSize = 32;
            start = Button(panel.transform, "Iniciar nova partida", 150, flow.StartGame);
            resume = Button(panel.transform, "Continuar", 90, flow.Resume);
            restart = Button(panel.transform, "Reiniciar fase", 30, flow.RestartLevel);
            menu = Button(panel.transform, "Menu inicial", -30, flow.ReturnToMenu);
            volumes = Label(panel.transform, "", new Vector2(0, -95), new Vector2(600, 40), 20);
            var musicDown = Button(panel.transform, "Musica -", -150, () => Volume(true, -0.1f), -150, 135);
            var musicUp = Button(panel.transform, "Musica +", -150, () => Volume(true, 0.1f), 150, 135);
            var effectsDown = Button(panel.transform, "Efeitos -", -210, () => Volume(false, -0.1f), -150, 135);
            var effectsUp = Button(panel.transform, "Efeitos +", -210, () => Volume(false, 0.1f), 150, 135);
            hud.transform.SetAsLastSibling();
            pauseView = new PauseMenuView(transform, resume, restart, menu, musicDown, musicUp, effectsDown, effectsUp);
            if (EventSystem.current == null)
            {
                var events = new GameObject("Sandbox EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                events.transform.SetParent(transform, false);
            }
            session.Changed += Refresh;
            Refresh();
        }

        private void Volume(bool music, float delta)
        {
            if (music) audioService.SetMusicVolume(audioService.MusicVolume + delta);
            else audioService.SetEffectsVolume(audioService.EffectsVolume + delta);
            Refresh();
        }
        private void Refresh()
        {
            var state = session.State;
            pauseView.SetVisible(state == SessionState.Paused);
            panel.SetActive(state != SessionState.Playing && state != SessionState.Paused);
            title.text = state switch
            {
                SessionState.Menu => flow.LevelTitle,
                SessionState.Paused => "Pausa",
                SessionState.GameOver => "Game Over",
                SessionState.Victory => "Lar, doce lar!\nVocê encontrou o caminho de volta para casa!",
                _ => "Sandbox"
            };
            start.gameObject.SetActive(state == SessionState.Menu || state == SessionState.GameOver || state == SessionState.Victory);
            resume.gameObject.SetActive(state == SessionState.Paused);
            restart.gameObject.SetActive(state == SessionState.Paused);
            menu.gameObject.SetActive(state != SessionState.Menu);
            volumes.text = $"Musica: {audioService.MusicVolume:P0}    Efeitos: {audioService.EffectsVolume:P0}";
            pauseView.SetVolumes(audioService.MusicVolume, audioService.EffectsVolume);
            if (state != lastState && (panel.activeSelf || state == SessionState.Paused) && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject((state == SessionState.Paused ? resume : start).gameObject);
            lastState = state;
        }
        private Text Label(Transform parent, string text, Vector2 position, Vector2 size, int fontSize)
        {
            var item = new GameObject(text, typeof(RectTransform), typeof(Text));
            Place(item, parent, position, size);
            var label = item.GetComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(1f, 0.92f, 0.73f);
            label.raycastTarget = false;
            return label;
        }
        private Button Button(Transform parent, string text, float y, UnityAction action, float x = 0, float width = 380)
        {
            var item = new GameObject(text, typeof(RectTransform), typeof(Image), typeof(Button));
            Place(item, parent, new Vector2(x, y), new Vector2(width, 48));
            item.GetComponent<Image>().color = new Color(0.20f, 0.36f, 0.28f);
            Label(item.transform, text, Vector2.zero, new Vector2(width, 48), 22);
            var button = item.GetComponent<Button>();
            button.onClick.AddListener(action);
            return button;
        }
        private static void Place(GameObject item, Transform parent, Vector2 position, Vector2 size)
        {
            item.transform.SetParent(parent, false);
            var rect = item.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
        private void OnDestroy() { if (session != null) session.Changed -= Refresh; }
    }
}
