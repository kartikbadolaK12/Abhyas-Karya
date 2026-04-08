using UnityEngine;

public class QuestionManager : MonoBehaviour
{
    public static QuestionManager instance;

    public GameObject[] questionImages;
    public GameObject[] choiceBoxes;   // BoxsChoice objects

    public string[] correctAnswers;
public GameObject restartObject;
public GameObject CenterPanel;
public GameObject answerPanel;
    int currentQuestion = 0;

    void Awake()
    {
        instance = this;
    }

    public bool CheckAnswer(string alphabet)
    {
        return alphabet == correctAnswers[currentQuestion];
    }

    public void NextQuestion()
    {
        // disable current
        questionImages[currentQuestion].SetActive(false);
        choiceBoxes[currentQuestion].SetActive(false);

        currentQuestion++;

        if (currentQuestion < questionImages.Length)
        {
            questionImages[currentQuestion].SetActive(true);
            choiceBoxes[currentQuestion].SetActive(true);
        }
        else
        {
            Debug.Log("All Questions Completed");
            restartObject.SetActive(true);
            CenterPanel.SetActive(false);
            answerPanel.SetActive(false);
        }
    }
}