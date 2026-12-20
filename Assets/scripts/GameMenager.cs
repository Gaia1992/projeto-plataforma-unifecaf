using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static int score;

    private TextMeshProUGUI ScoreText;

    void Start()
    {
        score = 0;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (ScoreText == null)
        {
            GameObject scoreObj = GameObject.Find("ScoreText");
            if (scoreObj != null)
            {
                ScoreText = scoreObj.GetComponent<TextMeshProUGUI>();
            }
        }

        if (ScoreText != null)
        {
            ScoreText.text = score.ToString();
        }
    }
}