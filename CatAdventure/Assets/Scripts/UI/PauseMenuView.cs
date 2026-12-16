using UnityEngine;
using UnityEngine.UI;

namespace CatAdventure.UI
{
    // Reuse the original Button instances/events. Restore their legacy presentation
    // before victory/Game Over so those screens are unaffected by the pause theme.
    public sealed class PauseMenuView
    {
        private readonly GameObject canvas;
        private readonly Transform body;
        private readonly Text volumes;
        private readonly ButtonSnapshot[] buttons;
        private bool visible;
        public PauseMenuView(Transform parent,params Button[] source)
        {
            var layout=MenuTheme.Canvas(parent,"Pause Menu Canvas",out canvas);
            canvas.GetComponent<Canvas>().sortingOrder=1;
            body=MenuTheme.Image(layout,"Pause cream panel","Panel",new Vector2(0,-100),new Vector2(1010,750),true).transform;
            body.localScale=new Vector3(.88f,.88f,1);
            var badge=MenuTheme.Image(body,"Pause title badge","Button",new Vector2(0,362),new Vector2(650,140),true);
            MenuTheme.Label(badge.transform,"Pause title","Pausa",Vector2.zero,new Vector2(400,100),68,true);
            foreach(float side in new[]{-1f,1f})
            {
                MenuTheme.Image(badge.transform,"Title paw","Paw",new Vector2(side*250,0),new Vector2(70,70)).color=MenuTheme.Brown;
                foreach(float y in new[]{235f,-65f})
                    MenuTheme.Image(body,"Panel decorative paw","Paw",new Vector2(side*420,y),new Vector2(65,65)).color=new Color(.85f,.43f,.14f,.22f);
            }
            var separator=new GameObject("Volume separator",typeof(RectTransform),typeof(Image));
            MenuTheme.Place(separator,body,new Vector2(0,-95),new Vector2(640,4));
            separator.GetComponent<Image>().color=new Color(.85f,.49f,.23f,.5f);separator.GetComponent<Image>().raycastTarget=false;
            MenuTheme.Image(body,"Volume paw","Paw",new Vector2(0,-95),new Vector2(35,35)).color=MenuTheme.Brown;
            volumes=MenuTheme.Label(body,"Pause volume percentages","",new Vector2(0,-140),new Vector2(760,60),34);
            buttons=new ButtonSnapshot[source.Length];for(int i=0;i<source.Length;i++)buttons[i]=new ButtonSnapshot(source[i]);
            canvas.SetActive(false);
        }
        public void SetVisible(bool value)
        {
            if(visible==value)return;visible=value;
            if(value)
            {
                canvas.SetActive(true);
                var positions=new[]{new Vector2(0,205),new Vector2(0,91),new Vector2(0,-23),
                    new Vector2(-205,-214),new Vector2(205,-214),new Vector2(-205,-298),new Vector2(205,-298)};
                for(int i=0;i<buttons.Length;i++)MenuTheme.Style(buttons[i].Button,body,positions[i],i<3?new Vector2(610,104):new Vector2(320,84),i<3?42:34);
            }
            else
            {
                foreach(var button in buttons)button.Restore();canvas.SetActive(false);
            }
        }
        public void SetVolumes(float music,float effects)=>volumes.text=$"Música: {music:P0}    Efeitos: {effects:P0}";

        private sealed class RectSnapshot
        {
            private readonly RectTransform rect;private readonly Transform parent;private readonly int sibling;
            private readonly Vector2 min,max,pivot,size,position;private readonly Vector3 scale;
            public RectSnapshot(RectTransform value)
            {rect=value;parent=rect.parent;sibling=rect.GetSiblingIndex();min=rect.anchorMin;max=rect.anchorMax;pivot=rect.pivot;size=rect.sizeDelta;position=rect.anchoredPosition;scale=rect.localScale;}
            public void Restore(){rect.SetParent(parent,false);rect.SetSiblingIndex(sibling);rect.anchorMin=min;rect.anchorMax=max;rect.pivot=pivot;rect.sizeDelta=size;rect.anchoredPosition=position;rect.localScale=scale;}
        }
        private sealed class ButtonSnapshot
        {
            public readonly Button Button;
            private readonly RectSnapshot rect,labelRect;private readonly Image image;private readonly Text label;
            private readonly Sprite sprite;private readonly Image.Type imageType;private readonly Color color,textColor;
            private readonly ColorBlock colors;private readonly string text;private readonly FontStyle fontStyle;
            private readonly int fontSize,min,max;private readonly bool bestFit,outlineEnabled;
            public ButtonSnapshot(Button value)
            {
                Button=value;rect=new RectSnapshot(value.GetComponent<RectTransform>());image=value.GetComponent<Image>();label=value.GetComponentInChildren<Text>(true);
                labelRect=new RectSnapshot(label.rectTransform);sprite=image.sprite;imageType=image.type;color=image.color;colors=value.colors;
                text=label.text;textColor=label.color;fontStyle=label.fontStyle;fontSize=label.fontSize;bestFit=label.resizeTextForBestFit;min=label.resizeTextMinSize;max=label.resizeTextMaxSize;
                var outline=label.GetComponent<Outline>();outlineEnabled=outline!=null&&outline.enabled;
            }
            public void Restore()
            {
                rect.Restore();labelRect.Restore();image.sprite=sprite;image.type=imageType;image.color=color;Button.colors=colors;
                label.text=text;label.color=textColor;label.fontStyle=fontStyle;label.fontSize=fontSize;label.resizeTextForBestFit=bestFit;label.resizeTextMinSize=min;label.resizeTextMaxSize=max;
                var outline=label.GetComponent<Outline>();if(outline!=null)outline.enabled=outlineEnabled;
            }
        }
    }
}
