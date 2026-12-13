using UnityEngine;

namespace CatAdventure.Collectibles
{
    public sealed class CollectionFeedback : MonoBehaviour
    {
        private float age;
        private void Update()
        {
            age += Time.deltaTime;
            transform.localScale += Vector3.one * Time.deltaTime;
            var renderer = GetComponent<SpriteRenderer>();
            renderer.color = new Color(1f, 1f, 1f, Mathf.Clamp01(1f - age / 0.25f));
            if (age >= 0.25f) Destroy(gameObject);
        }
    }
}
