using UnityEngine;
using UnityEngine.UI;

public class ImageSelection : MonoBehaviour
{
    public GameObject[] questionImages;
    public GameObject[] answerImages;

    public Button[] questionButtons;   // drag question buttons here

    public GameObject butterflyParent;
    public GameObject butterfly;
    public GameObject wrong;
    public GameObject restartButton;

    int currentQuestion = 0;

    public float timeBetweenQuestions = 2f;
    public float disableTime = 1f;

    void Start()
    {
        for (int i = 0; i < questionImages.Length; i++)
        {
            questionImages[i].SetActive(false);
            answerImages[i].SetActive(false);
        }

        butterflyParent.SetActive(false);
        butterfly.SetActive(false);
        wrong.SetActive(false);

        questionImages[0].SetActive(true);
    }

    public void CorrectAnswer()
    {
        questionImages[currentQuestion].SetActive(false);
        answerImages[currentQuestion].SetActive(true);

        butterflyParent.SetActive(true);
        butterfly.SetActive(true);
        wrong.SetActive(false);

        Invoke("NextQuestion", timeBetweenQuestions);
    }

    public void WrongAnswer()
    {
        DisableQuestionButtons();

        butterflyParent.SetActive(true);
        wrong.SetActive(true);
        butterfly.SetActive(false);

        Invoke("HideWrong", timeBetweenQuestions);
        Invoke("EnableQuestionButtons", disableTime);
    }
void DisableQuestionButtons()
{
    foreach (GameObject obj in questionImages)
    {
        Button[] buttons = obj.GetComponentsInChildren<Button>();

        foreach (Button btn in buttons)
        {
            btn.interactable = false;
        }
    }
}

void EnableQuestionButtons()
{
    foreach (GameObject obj in questionImages)
    {
        Button[] buttons = obj.GetComponentsInChildren<Button>();

        foreach (Button btn in buttons)
        {
            btn.interactable = true;
        }
    }
}

    void HideWrong()
    {
        butterflyParent.SetActive(false);
    }

    void NextQuestion()
    {
        butterflyParent.SetActive(false);

        answerImages[currentQuestion].SetActive(false);

        currentQuestion++;

        if (currentQuestion < questionImages.Length)
        {
            questionImages[currentQuestion].SetActive(true);
        }
        else
        {
            Debug.Log("Activity Finished");
            restartButton.SetActive(true);
        }
    }
}