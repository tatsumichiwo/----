using UnityEngine;
using System.Collections;

public class ScheduleExecutor : MonoBehaviour
{
    public Transform slotParent; // スロット10個が入っている親(ScheduleManager)
    public ActionManager actionManager; // MP管理をしているスクリプト

    public void ExecuteSchedule()
    {
        StartCoroutine(RunSlotsRoutine());
    }

    private IEnumerator RunSlotsRoutine()
    {
        // 10個のスロットを一つずつ順番に見ていく
        foreach (Transform slot in slotParent)
        {
            // スロットの中に「作業ボタン(DraggableAction)」が入っているかチェック
            if (slot.childCount > 0)
            {
                // 中にあるボタンを取得
                GameObject actionObj = slot.GetChild(0).gameObject;
                
                // そのボタンが持っている「クリックした時の機能」を呼び出す
                // ※ボタンの名前に合わせて実行する処理を分岐させます
                ExecuteActionByName(actionObj.name);

                // 1秒待ってから次のスロットへ（演出用）
                yield return new WaitForSeconds(1.0f);
            }
        }
        Debug.Log("本日の業務がすべて終了しました！");
    }

    private void ExecuteActionByName(string actionName)
    {
        // ボタンの名前に含まれる文字で、どのアクションか判断する
        if (actionName.Contains("Meeting")) actionManager.ClickMeetingButton();
        else if (actionName.Contains("Patrol")) actionManager.ClickPatrolButton();
        else if (actionName.Contains("Drawing")) actionManager.ClickDrawingButton();
        else if (actionName.Contains("Safety")) actionManager.ClickSafetyPaperButton();
        
        // 実行したカードを消す、または半透明にするなどの処理を入れるとより良くなります
    }
}