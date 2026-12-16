using UnityEngine;

namespace CatAdventure.UI
{
    // Uniformly fit the 1920x1080 composition; never stretch menu artwork.
    public sealed class MenuViewport : MonoBehaviour
    {
        private void OnEnable() => Fit();
        private void OnRectTransformDimensionsChange() => Fit();
        private void LateUpdate() => Fit();
        public void Fit()
        {
            var parent=transform.parent as RectTransform;
            if(parent==null||parent.rect.width<=0||parent.rect.height<=0)return;
            float scale=Mathf.Min(parent.rect.width/1920f,parent.rect.height/1080f);
            transform.localScale=new Vector3(scale,scale,1);
        }
    }
}
