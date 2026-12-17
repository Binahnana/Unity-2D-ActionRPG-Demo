using System.Collections.Generic;
using Demo.Core;
using UnityEngine;
using UnityEngine.UI;
namespace Demo
{
    public class Mission : MonoBehaviour
    {
        public const string RedDotPath = "Main/Mission";
        public GameObject MissionCanvas;
        public GameObject Mission1;
        public Transform Canvas;
        public Text DetailText;
        public void OnEnable() => EventCenter.Subscribe<MissionCompletedEvent>(OnMissionCompleted);
        private void OnDisable() => EventCenter.Unsubscribe<MissionCompletedEvent>(OnMissionCompleted);
        private MissionStart ItemAt(int i) => Canvas.GetChild(i).GetComponent<MissionStart>();
        private void OnMissionCompleted(MissionCompletedEvent evt)
        {
            bool newlyCompleted = false;
            if (Canvas != null) for (int i = 0; i < Canvas.childCount; i++)
            {
                MissionStart ms = ItemAt(i);
                if (ms == null || ms.MissionName != evt.MissionName) continue;
                if (!ms.finished) { ms.SetFinished(true); newlyCompleted = true; }
                break;
            }
            if (newlyCompleted && (MissionCanvas == null || !MissionCanvas.activeInHierarchy)) RedDotSystem.AddCount(RedDotPath, 1);
        }
        public void CollectCompletedMissions(ISet<string> target)
        {
            if (target == null || Canvas == null) return;
            for (int i = 0; i < Canvas.childCount; i++)
                if (ItemAt(i) is MissionStart ms && ms.finished && !string.IsNullOrEmpty(ms.MissionName)) target.Add(ms.MissionName);
        }
        public void RestoreCompletedMissions(ICollection<string> completedNames)
        {
            if (Canvas == null) return;
            for (int i = 0; i < Canvas.childCount; i++)
                if (ItemAt(i) is MissionStart ms) ms.SetFinished(completedNames != null && completedNames.Contains(ms.MissionName));
        }
        public void Open()
        {
            if (UIManager.Instance != null) UIManager.Instance.OpenPopup("Mission");
            else if (MissionCanvas != null) MissionCanvas.SetActive(true);
            RedDotSystem.Clear(RedDotPath); BindList(); ShowFirst();
        }
        public void Exit()
        {
            if (UIManager.Instance != null) UIManager.Instance.ClosePopup("Mission");
            else if (MissionCanvas != null) MissionCanvas.SetActive(false);
        }
        public void Select(MissionStart item)
        {
            if (item == null) return;
            for (int i = 0; i < Canvas.childCount; i++)
                if (ItemAt(i) is MissionStart ms) ms.SetSelected(ms == item);
            item.ShowDetail();
        }
        private void BindList()
        {
            for (int i = 0; i < Canvas.childCount; i++)
                if (ItemAt(i) is MissionStart item) { item.owner = this; item.Missiontext = DetailText; item.RefreshLabel(); }
        }
        private void ShowFirst()
        {
            if (DetailText == null || Canvas.childCount == 0) return;
            MissionStart first = ItemAt(0);
            if (first != null) Select(first); else DetailText.text = "";
        }
    }
}
