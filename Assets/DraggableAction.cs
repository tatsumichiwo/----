using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggableAction : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Transform parentAfterDrag; // ドラッグ終了後に戻る場所
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        // ドラッグ中の判定をスムーズにするためのコンポーネントを取得
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    // ドラッグ開始時
    public void OnBeginDrag(PointerEventData eventData)
    {
        parentAfterDrag = transform.parent; // 元の親（リストなど）を覚えておく
        transform.SetParent(transform.root); // 一番手前に表示されるように親を一時変更
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false; // マウスが自分を貫通して下のスロットに届くようにする
    }

    // ドラッグ中
    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition; // マウスに追従
    }

    // ドラッグ終了時
    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(parentAfterDrag); // 決定した親（スロットまたは元の場所）に戻る
        canvasGroup.blocksRaycasts = true; // マウス判定を元に戻す
        
        // 位置をスロットの真ん中にリセット
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

    // スロット側から「ここが新しい親だよ」と教えてもらうための関数
    public void SetNewParent(Transform newParent)
    {
        parentAfterDrag = newParent;
    }
}