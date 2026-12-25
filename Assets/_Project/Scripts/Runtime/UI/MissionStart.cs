using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public class MissionStart : MonoBehaviour
    {
        public string MissionName;
        public string MissionScription;
        public bool finished;
        public Text Missiontext;
        public Mission owner;
        private static readonly Color NormalBgColor = new Color(0.74f, 0.68f, 0.62f, 0.94f);
        private static readonly Color SelectedBgColor = new Color(1.00f, 0.87f, 0.62f, 1.00f);
        private static readonly Color NormalTextColor = new Color(0.86f, 0.80f, 0.70f, 1f);
        private static readonly Color SelectedTextColor = new Color(1.00f, 0.89f, 0.54f, 1f);
        private Text label;
        private Image bgImage;
        private bool selected;
        private void Awake()
        {
            label = GetComponentInChildren<Text>();
            bgImage = GetComponent<Image>();
            ApplyVisualState();
        }
        public void Onclick()
        {
            if (owner != null) owner.Select(this);
            else { selected = true; ApplyVisualState(); ShowDetail(); }
        }
        public void SetSelected(bool value)
        {
            selected = value;
            ApplyVisualState();
        }
        private void ApplyVisualState()
        {
            if (bgImage == null) bgImage = GetComponent<Image>();
            if (label == null) label = GetComponentInChildren<Text>();
            if (bgImage != null) bgImage.color = selected ? SelectedBgColor : NormalBgColor;
            if (label != null) label.color = selected ? SelectedTextColor : NormalTextColor;
        }
        public void SetFinished(bool value)
        {
            finished = value;
            RefreshLabel();
            if (selected) ShowDetail();
        }
        public void RefreshLabel()
        {
            if (label == null) label = GetComponentInChildren<Text>();
            if (label != null) label.text = MissionName + (finished ? "（已完成）" : "");
        }
        public void ShowDetail()
        {
            if (Missiontext != null)
                Missiontext.text = MissionName + "\n" + MissionScription + (finished ? "\n\n已完成" : "");
        }
    }
}
