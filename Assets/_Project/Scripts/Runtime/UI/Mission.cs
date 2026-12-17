using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Demo.Core;

namespace Demo
{
    public class Mission : MonoBehaviour
    {
        public const string RedDotPath = "Main/Mission";

        public GameObject MissionCanvas;
        public GameObject Mission1;
        public Transform Canvas;      // Content：任务条目都摆在这底下
        public Text DetailText;       // 显示任务详情的文字
        public void OnEnable()
        {
            EventCenter.Subscribe<MissionCompletedEvent>(OnMissionCompleted);
        }
        private void OnDisable()
        {
            EventCenter.Unsubscribe<MissionCompletedEvent>(OnMissionCompleted);
        }
        private void OnMissionCompleted(MissionCompletedEvent evt)
        {
            bool newlyCompleted = false;
            if (Canvas != null)
            {
                for (int i = 0; i < Canvas.childCount; i++)
                {
                    MissionStart ms = Canvas.GetChild(i).GetComponent<MissionStart>();
                    if (ms != null && ms.MissionName == evt.MissionName)
                    {
                        if (!ms.finished)
                        {
                            ms.SetFinished(true);
                            newlyCompleted = true;
                        }
                        break;
                    }
                }
            }

            if (newlyCompleted && (MissionCanvas == null || !MissionCanvas.activeInHierarchy))
            {
                RedDotSystem.AddCount(RedDotPath, 1);
            }
        }

        public void CollectCompletedMissions(ISet<string> target)
        {
            if (target == null || Canvas == null) return;

            for (int i = 0; i < Canvas.childCount; i++)
            {
                MissionStart ms = Canvas.GetChild(i).GetComponent<MissionStart>();
                if (ms != null && ms.finished && !string.IsNullOrEmpty(ms.MissionName))
                    target.Add(ms.MissionName);
            }
        }

        public void RestoreCompletedMissions(ICollection<string> completedNames)
        {
            if (Canvas == null) return;

            for (int i = 0; i < Canvas.childCount; i++)
            {
                MissionStart ms = Canvas.GetChild(i).GetComponent<MissionStart>();
                if (ms == null) continue;

                bool done = completedNames != null && completedNames.Contains(ms.MissionName);
                ms.SetFinished(done);
            }
        }

        public void Open()
        {
            if (UIManager.Instance != null)
                UIManager.Instance.OpenPopup("Mission");
            else if (MissionCanvas != null)
                MissionCanvas.SetActive(true);

            RedDotSystem.Clear(RedDotPath);
            BindList();
            ShowFirst();
        }

        public void Exit()
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ClosePopup("Mission");
            else if (MissionCanvas != null)
                MissionCanvas.SetActive(false);   // 条目是场景里摆好的，只隐藏不销毁
        }

        // 点某条任务：详情切到它
        public void Select(MissionStart item)
        {
            if (item == null) return;

            for (int i = 0; i < Canvas.childCount; i++)
            {
                MissionStart ms = Canvas.GetChild(i).GetComponent<MissionStart>();
                if (ms != null) ms.SetSelected(ms == item);
            }

            item.ShowDetail();
        }

        // 把详情文字接给每个条目（预制体里存不了场景引用，只能运行时接）
        void BindList()
        {
            for (int i = 0; i < Canvas.childCount; i++)
            {
                MissionStart item = Canvas.GetChild(i).GetComponent<MissionStart>();
                if (item == null) continue;

                item.owner = this;
                item.Missiontext = DetailText;
                item.RefreshLabel();   // 已完成的任务在这里补上"（已完成）"
            }
        }

        void ShowFirst()
        {
            if (DetailText == null || Canvas.childCount == 0) return;

            MissionStart first = Canvas.GetChild(0).GetComponent<MissionStart>();
            if (first != null) Select(first);
            else DetailText.text = "";
        }
    }
}
