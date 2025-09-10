using TMPro;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    public static ScoreKeeper instance;
    private int totalScore = 0;

    public TextMeshProUGUI killPoints;

    private void Awake()
    {
        instance = this;
    }

    public void AddScore(int amount)
    {
        totalScore += amount;

        if (killPoints != null)
        {
            killPoints.text = "Kill Points: " + totalScore.ToString();
        }

        Debug.Log("Total Points: " + totalScore);
    }
}