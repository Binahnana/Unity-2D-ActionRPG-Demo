using UnityEngine;
using UnityEngine.UI;

namespace Demo
{
    public class MissionStart : MonoBehaviour
    {
        public string MissionName;
        public string MissionScription;
        public bool finished;          // 勾上就显示"已完成"

        public Text Missiontext;       // 详情文字，由 Mission 打开时接上
        public Mission owner;          // 所属的任务面板

        private Text label;            // 列表上那行字
        private bool selected;         // 当前是不是详情里显示的那条

        private void Awake()
        {
            label = GetComponentInChildren<Text>();
        }

        public void Onclick()
        {
            if (owner != null) owner.Select(this);
            else { selected = true; ShowDetail(); }
        }

        public void SetSelected(bool value)
        {
            selected = value;
        }

        // 任务完成时调用：列表和详情都变成"已完成"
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
            if (Missiontext == null) return;
            Missiontext.text = MissionName + "\n" + MissionScription + (finished ? "\n\n已完成" : "");
        }
    }
}
