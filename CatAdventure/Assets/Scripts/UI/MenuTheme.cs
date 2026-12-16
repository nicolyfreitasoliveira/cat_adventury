using UnityEngine;
using UnityEngine.UI;

namespace CatAdventure.UI
{
    public static class MenuTheme
    {
        public static readonly Color Brown=new Color(.29f,.14f,.065f);
        public static readonly Color Cream=new Color(1,.95f,.80f);
        public static Sprite Sprite(string name)=>Resources.Load<Sprite>("MenuArt/"+name);
        public static Transform Canvas(Transform parent,string name,out GameObject canvasObject)
        {
            canvasObject=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvasObject.transform.SetParent(parent,false);canvasObject.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=canvasObject.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            return Layout(canvasObject.transform);
        }
        public static Transform Layout(Transform parent)
        {
            var obj=new GameObject("Menu 1920 Layout",typeof(RectTransform),typeof(MenuViewport));
            Place(obj,parent,Vector2.zero,new Vector2(1920,1080));return obj.transform;
        }
        public static void Place(GameObject obj,Transform parent,Vector2 position,Vector2 size)
        {
            obj.transform.SetParent(parent,false);var r=obj.GetComponent<RectTransform>();
            r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;r.sizeDelta=size;r.anchoredPosition=position;
        }
        public static Image Image(Transform parent,string name,string sprite,Vector2 position,Vector2 size,bool sliced=false)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Image));Place(obj,parent,position,size);
            var image=obj.GetComponent<Image>();image.sprite=Sprite(sprite);image.raycastTarget=false;
            image.type=sliced?UnityEngine.UI.Image.Type.Sliced:UnityEngine.UI.Image.Type.Simple;
            image.preserveAspect=!sliced;return image;
        }
        public static Text Label(Transform parent,string name,string value,Vector2 position,Vector2 size,int fontSize,bool light=false)
        {
            var obj=new GameObject(name,typeof(RectTransform),typeof(Text));Place(obj,parent,position,size);
            var text=obj.GetComponent<Text>();text.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text=value;text.fontSize=fontSize;text.fontStyle=FontStyle.Bold;text.alignment=TextAnchor.MiddleCenter;
            text.color=light?Cream:Brown;text.raycastTarget=false;
            if(light)Outline(text);return text;
        }
        public static void Outline(Text text)
        {
            var edge=text.GetComponent<UnityEngine.UI.Outline>();if(edge==null)edge=text.gameObject.AddComponent<UnityEngine.UI.Outline>();
            edge.enabled=true;edge.effectColor=Brown;edge.effectDistance=new Vector2(3,-3);edge.useGraphicAlpha=true;
        }
        public static string Portuguese(string value)=>value.Replace("Musica","Música").Replace("mecanicas","mecânicas");
        public static void Style(Button button,Transform parent,Vector2 position,Vector2 size,int fontSize=40)
        {
            Place(button.gameObject,parent,position,size);var image=button.GetComponent<Image>();
            image.sprite=Sprite("Button");image.type=UnityEngine.UI.Image.Type.Sliced;image.color=Color.white;
            var text=button.GetComponentInChildren<Text>(true);text.text=Portuguese(text.text);
            text.color=Cream;text.fontStyle=FontStyle.Bold;text.fontSize=fontSize;text.resizeTextForBestFit=true;
            text.resizeTextMinSize=24;text.resizeTextMaxSize=fontSize;
            var rect=text.rectTransform;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;
            rect.offsetMin=new Vector2(18,10);rect.offsetMax=new Vector2(-18,-10);Outline(text);
            var colors=button.colors;colors.normalColor=Color.white;colors.highlightedColor=new Color(1,.95f,.83f);
            colors.selectedColor=colors.highlightedColor;colors.pressedColor=new Color(.83f,.66f,.47f);colors.fadeDuration=.08f;button.colors=colors;
        }
    }
}
