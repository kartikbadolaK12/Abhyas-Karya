using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragAlphabet : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    RectTransform rectTransform;
    Canvas canvas;
    CanvasGroup canvasGroup;

    Vector2 startPos;
    Transform startParent;
    int startSiblingIndex;

    GameObject placeholder;

    public bool droppedInBox = false;
    public string alphabet;

    public static bool dragLocked = false;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();

        startPos = rectTransform.anchoredPosition;
        startParent = transform.parent;
        startSiblingIndex = transform.GetSiblingIndex();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (dragLocked) return;

        droppedInBox = false;

        canvasGroup.blocksRaycasts = false;

        // Create placeholder to keep grid position
        placeholder = new GameObject("Placeholder");
        RectTransform phRect = placeholder.AddComponent<RectTransform>();
        phRect.sizeDelta = rectTransform.sizeDelta;

        LayoutElement le = placeholder.AddComponent<LayoutElement>();
        le.preferredWidth = rectTransform.rect.width;
        le.preferredHeight = rectTransform.rect.height;

        placeholder.transform.SetParent(startParent);
        placeholder.transform.SetSiblingIndex(startSiblingIndex);

        // Move dragged object to canvas
        transform.SetParent(canvas.transform);
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (dragLocked) return;

        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (dragLocked) return;

        if (!droppedInBox)
        {
            ReturnToStart();
        }

        if (placeholder != null)
        {
            Destroy(placeholder);
        }
    }

    public void ReturnToStart()
    {
        transform.SetParent(startParent);
        transform.SetSiblingIndex(startSiblingIndex);
        rectTransform.anchoredPosition = startPos;

        if (placeholder != null)
        {
            Destroy(placeholder);
        }
    }
}