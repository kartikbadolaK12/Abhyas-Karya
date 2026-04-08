using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class DropBox : MonoBehaviour, IDropHandler
{
    public GameObject cloud;
    public GameObject shabhash;
    public GameObject punahKoshish;

    public float nextQuestionDelay = 3f;

    public AudioSource currentAudio;

    public void OnDrop(PointerEventData eventData)
    {
        if (DragAlphabet.dragLocked) return;

        DragAlphabet.dragLocked = true;

        DragAlphabet dragItem = eventData.pointerDrag.GetComponent<DragAlphabet>();

        if (dragItem != null)
        {
            if (currentAudio != null && currentAudio.isPlaying)
            {
                currentAudio.Stop();
            }

            if (QuestionManager.instance.CheckAnswer(dragItem.alphabet))
            {
                dragItem.droppedInBox = true;

                RectTransform dragRect = dragItem.GetComponent<RectTransform>();
                RectTransform dropRect = GetComponent<RectTransform>();

                dragRect.SetParent(dropRect);
                dragRect.anchorMin = new Vector2(0.5f, 0.5f);
                dragRect.anchorMax = new Vector2(0.5f, 0.5f);
                dragRect.pivot = new Vector2(0.5f, 0.5f);
                dragRect.anchoredPosition = Vector2.zero;
                dragRect.localScale = Vector3.one;

                cloud.SetActive(true);
                shabhash.SetActive(true);
                punahKoshish.SetActive(false);

                StartCoroutine(NextQuestionDelay(dragItem));
            }
            else
            {
                dragItem.ReturnToStart();

                cloud.SetActive(true);
                shabhash.SetActive(false);
                punahKoshish.SetActive(true);

                StartCoroutine(HideCloud());
            }
        }
    }

    IEnumerator NextQuestionDelay(DragAlphabet dragItem)
    {
        yield return new WaitForSeconds(nextQuestionDelay);

        dragItem.gameObject.SetActive(false);
        cloud.SetActive(false);

        QuestionManager.instance.NextQuestion();

        DragAlphabet.dragLocked = false;
    }

    IEnumerator HideCloud()
    {
        yield return new WaitForSeconds(nextQuestionDelay);

        cloud.SetActive(false);

        DragAlphabet.dragLocked = false;
    }
}