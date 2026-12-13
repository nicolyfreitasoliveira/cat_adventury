using CatAdventure.Core;
using CatAdventure.Player;
using CatAdventure.Levels;
using UnityEngine;
using UnityEngine.UI;

namespace CatAdventure.UI
{
    public sealed class HUDPresenter : MonoBehaviour
    {
        private GameSession session;
        private Text label;
        private PlayerEnergy energy;
        private Image energyFill;
        private Text energyLabel;
        [SerializeField] private Color filledHeart = new Color(1f, 0.35f, 0.4f);
        [SerializeField] private Color emptyHeart = new Color(0.25f, 0.25f, 0.25f);
        private HeartGraphic[] hearts;
        private LevelObjective objective;
        private Text objectiveLabel;
        public void Bind(GameSession source, Text target, LevelObjective goal = null, string levelTitle = null, PlayerEnergy resource = null)
        {
            session = source;
            energy = resource;
            label = target;
            objective = goal;
            // Three separate, anchored cards keep the HUD readable against sky/clouds.
            var lifeCard = Card("Lives", label.transform.parent, new Vector2(0, 1), new Vector2(135, -48), new Vector2(230, 70));
            var scoreCard = Card("Score", label.transform.parent, new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(370, 70));
            label.transform.SetParent(scoreCard, false);
            label.rectTransform.anchorMin = Vector2.zero; label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.sizeDelta = Vector2.zero; label.rectTransform.anchoredPosition = Vector2.zero;
            label.fontSize = 24;
            label.color = new Color(1f, 0.92f, 0.73f);
            hearts = new HeartGraphic[session.MaximumLives];
            float size = Mathf.Min(40f, 250f / hearts.Length);
            for (int i = 0; i < hearts.Length; i++)
            {
                var item = new GameObject("Life Heart " + (i + 1), typeof(RectTransform), typeof(HeartGraphic));
                item.transform.SetParent(lifeCard, false);
                var rect = item.GetComponent<RectTransform>();
                rect.anchorMin = rect.anchorMax = new Vector2(0, 0.5f);
                rect.sizeDelta = Vector2.one * size;
                rect.anchoredPosition = new Vector2(55f + i * size * 1.4f, 0);
                hearts[i] = item.GetComponent<HeartGraphic>();
                hearts[i].raycastTarget = false;
            }
            session.Changed += Refresh;
            if (objective != null)
            {
                var card = Card("Objective", lifeCard.parent, new Vector2(0.5f, 1), new Vector2(0, -117), new Vector2(820, 56));
                ObjectiveText(card, "Level title", levelTitle, 18, 13);
                objectiveLabel = ObjectiveText(card, "Objective progress", "", 20, -12);
                objective.Changed += RefreshObjective;
                RefreshObjective();
            }
            if (energy != null)
            {
                var card = Card("Energy", lifeCard.parent, Vector2.one, new Vector2(-180, -48), new Vector2(320, 70));
                var textObject = new GameObject("Energy label", typeof(RectTransform), typeof(Text));
                textObject.transform.SetParent(card, false);
                var rect = textObject.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(0, 14); rect.sizeDelta = new Vector2(290, 30);
                energyLabel = textObject.GetComponent<Text>(); energyLabel.font = label.font;
                energyLabel.fontSize = 20; energyLabel.alignment = TextAnchor.MiddleCenter;
                energyLabel.color = label.color; energyLabel.raycastTarget = false;
                var track = new GameObject("Energy track", typeof(RectTransform), typeof(Image));
                track.transform.SetParent(card, false);
                track.GetComponent<RectTransform>().sizeDelta = new Vector2(280, 16);
                track.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -15);
                track.GetComponent<Image>().raycastTarget = false;
                track.GetComponent<Image>().color = new Color(0.08f, 0.12f, 0.12f);
                var fill = new GameObject("Energy fill", typeof(RectTransform), typeof(Image));
                fill.transform.SetParent(track.transform, false);
                energyFill = fill.GetComponent<Image>(); energyFill.raycastTarget = false;
                energy.Changed += RefreshEnergy;
                RefreshEnergy();
            }
            Refresh();
        }
        private Text ObjectiveText(Transform parent, string name, string value, int size, float y)
        {
            var item = new GameObject(name, typeof(RectTransform), typeof(Text)); item.transform.SetParent(parent, false);
            var rect = item.GetComponent<RectTransform>(); rect.sizeDelta = new Vector2(800, 27); rect.anchoredPosition = new Vector2(0, y);
            var text = item.GetComponent<Text>(); text.text = value; text.font = label.font; text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter; text.color = label.color; text.raycastTarget = false;
            return text;
        }
        private void RefreshObjective()
        {
            objectiveLabel.text = $"PEIXES  {objective.Progress}/{objective.Required}  |  " +
                (objective.IsComplete ? "Objetivo cumprido: siga para a saída" : "Colete os itens para liberar a saída");
        }
        private static Transform Card(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            var card = new GameObject(name + " HUD card", typeof(RectTransform), typeof(Image), typeof(Outline));
            card.transform.SetParent(parent, false);
            var rect = card.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = size; rect.anchoredPosition = position;
            card.GetComponent<Image>().color = new Color(0.15f, 0.08f, 0.10f, 0.95f);
            card.GetComponent<Image>().raycastTarget = false;
            card.GetComponent<Outline>().effectColor = new Color(0.73f, 0.52f, 0.24f);
            card.GetComponent<Outline>().effectDistance = new Vector2(2, -2);
            return card.transform;
        }
        private void RefreshEnergy()
        {
            energyLabel.text = $"ENERGIA  {Mathf.CeilToInt(energy.Current)} / {energy.Maximum:0}";
            energyFill.rectTransform.anchorMin = Vector2.zero;
            energyFill.rectTransform.anchorMax = new Vector2(energy.Current / energy.Maximum, 1);
            energyFill.rectTransform.offsetMin = energyFill.rectTransform.offsetMax = Vector2.zero;
            energyFill.color = energy.IsExhausted ? new Color(0.8f, 0.48f, 0.28f) : new Color(0.32f, 0.76f, 0.60f);
        }
        private void Refresh()
        {
            label.text = $"Pontos: {session.Score}     Itens: {session.Items}";
            for (int i = 0; i < hearts.Length; i++) hearts[i].color = i < session.Lives ? filledHeart : emptyHeart;
        }
        private void OnDestroy()
        {
            if (session != null) session.Changed -= Refresh;
            if (energy != null) energy.Changed -= RefreshEnergy;
            if (objective != null) objective.Changed -= RefreshObjective;
        }
    }
}
