using UnityEngine;
using UnityEngine.EventSystems;

public class ActionSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        // ★ここに差し込む！（マウスを離した瞬間に必ず実行される場所）
        Debug.Log(gameObject.name + "：ドロップを検知しました！");

        // すでにスロットが埋まっている場合は受け付けない
        if (transform.childCount > 0) 
        {
            Debug.Log("スロットが既に埋まっています");
            return;
        }

        GameObject dropped = eventData.pointerDrag;
        
        // ドラッグしてきたモノがあるかチェック
        if (dropped == null) return;

        DraggableAction draggableAction = dropped.GetComponent<DraggableAction>();

        if (draggableAction != null)
        {
            draggableAction.SetNewParent(transform);
            Debug.Log(gameObject.name + " にアクションを固定しました！");
        }
        else
        {
            Debug.Log("ドロップされたモノに DraggableAction スクリプトが付いていません");
        }
    }
}