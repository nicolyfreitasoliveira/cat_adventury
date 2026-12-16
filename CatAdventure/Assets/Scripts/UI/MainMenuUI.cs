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
        private Text volumes;

        private void Start()
        {
            session = FindAnyObjectByType<GameSession>();
            if (session == null) session = new GameObject("Game Session").AddComponent<GameSession>();
            session.SetState(SessionState.Menu);
            if (!session.HasAudioSettings) session.SetAudioVolumes(.3f, .6f);
            var layout=MenuTheme.Canvas(transform,"Main Menu Canvas",out var canvas);
            var background=new GameObject("Blue sky",typeof(RectTransform),typeof(Image));
            background.transform.SetParent(canvas.transform,false);background.transform.SetAsFirstSibling();
            var rect=background.GetComponent<RectTransform>();rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
            rect.offsetMin=rect.offsetMax=Vector2.zero;
            background.GetComponent<Image>().sprite=MenuTheme.Sprite("Sky");background.GetComponent<Image>().raycastTarget=false;
            var bank=MenuTheme.Image(canvas.transform,"Bottom clouds","CloudBank",Vector2.zero,new Vector2(1920,108));
            bank.transform.SetSiblingIndex(1);
            bank.rectTransform.anchorMin=Vector2.zero;bank.rectTransform.anchorMax=new Vector2(1,0);
            bank.rectTransform.pivot=new Vector2(.5f,0);bank.rectTransform.sizeDelta=new Vector2(0,108);bank.rectTransform.anchoredPosition=Vector2.zero;
            var bankAspect=bank.gameObject.AddComponent<AspectRatioFitter>();bankAspect.aspectMode=AspectRatioFitter.AspectMode.WidthControlsHeight;bankAspect.aspectRatio=1600f/90f;
            MenuTheme.Image(layout,"Left cloud","CloudLarge",new Vector2(-790,240),new Vector2(380,170));
            MenuTheme.Image(layout,"Middle cloud","CloudSmall",new Vector2(-500,40),new Vector2(280,132));
            MenuTheme.Image(layout,"Right cloud","CloudLarge",new Vector2(615,100),new Vector2(380,170));
            MenuTheme.Image(layout,"High cloud","CloudHigh",new Vector2(790,405),new Vector2(312,150));
            MenuTheme.Image(layout,"CAT ADVENTURE title","Title",new Vector2(0,400),new Vector2(960,166));
            foreach(float side in new[]{-1f,1f})
                MenuTheme.Image(layout,"Title gold paw","GoldPaw",new Vector2(side*535,400),new Vector2(104,108));
            MenuTheme.Label(layout,"Subtitle","Um gatinho laranja procurando o caminho de casa",new Vector2(0,288),new Vector2(1500,70),40);
            var first=Button(layout,"Iniciar aventura",new Vector2(0,144),new Vector2(528,104),()=>Begin("Assets/Scenes/Campaign/Level01_Neighborhood.unity"));
            Button(layout,"Sandbox de mecanicas",new Vector2(0,18),new Vector2(528,104),()=>Begin("Assets/Scenes/Sandbox/Sandbox.unity"));
            Button(layout,"Musica -",new Vector2(-264,-120),new Vector2(480,100),()=>SetVolume(true,-.1f));
            Button(layout,"Musica +",new Vector2(264,-120),new Vector2(480,100),()=>SetVolume(true,.1f));
            Button(layout,"Efeitos -",new Vector2(-264,-240),new Vector2(480,100),()=>SetVolume(false,-.1f));
            Button(layout,"Efeitos +",new Vector2(264,-240),new Vector2(480,100),()=>SetVolume(false,.1f));
            volumes=MenuTheme.Label(layout,"Main menu volume percentages","",new Vector2(0,-340),new Vector2(1200,55),30);
            RefreshVolumes();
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
            RefreshVolumes();
        }
        private void RefreshVolumes()=>volumes.text=$"Música: {session.MusicVolume:P0}    Efeitos: {session.EffectsVolume:P0}";
        private Button Button(Transform parent,string name,Vector2 position,Vector2 size,UnityAction action)
        {
            // Keep stable object IDs used by existing tests/navigation; localize the displayed Text.
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image),typeof(Button));
            MenuTheme.Place(obj,parent,position,size);
            MenuTheme.Label(obj.transform,name+" label",MenuTheme.Portuguese(name),Vector2.zero,size,40,true);
            var button=obj.GetComponent<Button>();button.onClick.AddListener(action);MenuTheme.Style(button,parent,position,size);
            return button;
        }
    }
}
