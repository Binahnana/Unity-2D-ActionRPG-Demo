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
        private Text label;
        private bool selected;
        private void Awake() => label = GetComponentInChildren<Text>();
        public void Onclick()
        {
            if (owner != null) owner.Select(this);
            else { selected = true; ShowDetail(); }
        }
        public void SetSelected(bool value) => selected = value;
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
