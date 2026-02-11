using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;

// --- ここに定義を追加しました ---
public enum ActionType
{
    ACT01, // 安全書類作成
    ACT02, // 施工図作成
    ACT03, // 現場巡回
    ACT05, // 定例会議
}

[Serializable]
public class ActionData
{
    public ActionType Type;
    public string Name;
    public int HPCost;
    public int MPCost;
    public int TimeCost;
}
// ------------------------------

public class ActionManager : MonoBehaviour
{
    public GameManager gameManager;
    public PlayerStatus player;
    public WorkerSpawner workerSpawner;
    public TMP_Text messageText; 
    private StatusUI statusUI;
    public Transform spawnPoint; // 出現場所

    public List<ActionData> actions = new List<ActionData>();
    public int TimeSlot = 0;

    void Start()
    {
        statusUI = GetComponent<StatusUI>();
        if (player == null)
        {
            player = GetComponent<PlayerStatus>();
            if (player == null) player = gameObject.AddComponent<PlayerStatus>();
        }

        // データの初期化
        if (actions.Count == 0)
        {
            actions.Add(new ActionData { Type = ActionType.ACT01, Name = "安全書類作成", HPCost = 5, MPCost = 10, TimeCost = 1 });
            actions.Add(new ActionData { Type = ActionType.ACT02, Name = "施工図作成", HPCost = 15, MPCost = 10, TimeCost = 2 });
            actions.Add(new ActionData { Type = ActionType.ACT03, Name = "現場巡回", HPCost = 15, MPCost = 5, TimeCost = 1 });
            actions.Add(new ActionData { Type = ActionType.ACT05, Name = "定例会議", HPCost = 5, MPCost = 45, TimeCost = 2 });
        }

        if (statusUI != null) statusUI.UpdateUI();
        if (messageText != null) messageText.text = "";
    }

    public void ExecuteAction(ActionType type)
    {
        var action = actions.Find(a => a.Type == type);
        if (action == null || player == null) return;

        if (player.MP < action.MPCost)
        {
            ShowMessage("メンタルが不足しています！");
            return;
        }

        if (player.HP < action.HPCost)
        {
            ShowMessage("体力が不足しています！");
            return;
        }

        player.HP -= action.HPCost;
        player.MP -= action.MPCost;
        TimeSlot += action.TimeCost;

        if (statusUI != null)
        {
            statusUI.SetTimeSlot(TimeSlot);
            statusUI.UpdateUI();
        }

        if (type == ActionType.ACT03 && workerSpawner != null)
        {
            // spawnPointがセットされていない場合は警告
            if (spawnPoint == null)
            {
                Debug.LogWarning("SpawnPointがセットされていません");
            }
            else
            {
                workerSpawner.TrySpawnRandomWorker();
            }
        }

        if (TimeSlot >= 10 && gameManager != null)
        {
            gameManager.EveningPhase();
        }
    }

    private void ShowMessage(string msg)
    {
        if (messageText != null)
        {
            messageText.text = msg;
            CancelInvoke("ClearMessage");
            Invoke("ClearMessage", 2f);
        }
    }

    private void ClearMessage()
    {
        if (messageText != null) messageText.text = "";
    }

    public void ClickSafetyPaperButton() { ExecuteAction(ActionType.ACT01); } // 名前を合わせました
    public void ClickDrawingButton() { ExecuteAction(ActionType.ACT02); }
    public void ClickPatrolButton() { ExecuteAction(ActionType.ACT03); }
    public void ClickMeetingButton() { ExecuteAction(ActionType.ACT05); }

    // スロット実行用に、名前からアクションを判断する特別な命令を追加
    public void ExecuteByName(string actionName)
    {
        if (actionName.Contains("Safety")) ClickSafetyPaperButton();
        else if (actionName.Contains("Drawing")) ClickDrawingButton();
        else if (actionName.Contains("Patrol")) ClickPatrolButton();
        else if (actionName.Contains("Meeting")) ClickMeetingButton();
    }
}