using UnityEngine;

public class EnemyKill : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        int scoreToAdd = 0;

        if (other.CompareTag("Enemy"))
            scoreToAdd = 1;
        else if (other.CompareTag("Enemy2"))
            scoreToAdd = 3;
        else if (other.CompareTag("Enemy3"))
            scoreToAdd = 5;
        else if (other.CompareTag("Enemy4"))
            scoreToAdd = 10;

        if (scoreToAdd > 0)
        {
            AudioManager.PlaySFX(AudioManager.instance.breakk);
            ScoreKeeper.instance.AddScore(scoreToAdd);
            Destroy(other.gameObject);
            Destroy(gameObject);
        }

    }
}






// using TMPro;
// using UnityEngine;

// public class EnemyKill : MonoBehaviour
// {
//     private int Enemy = 0;

//     public TextMeshProUGUI killPoints;

//     private void OnTriggerEnter(Collider other)
//     {
//         if (other.transform.tag == "Enemy")
//         {
//             Enemy++;
//             killPoints.text = "KillPoints: " + Enemy.ToString();
//             Debug.Log("KillPoints: " + Enemy);
//             Destroy(other.gameObject);
//         }
//     }
// }



// using TMPro;
// using UnityEngine;

// public class EnemyKill : MonoBehaviour
// {
//     private int totalScore = 0;

//     public TextMeshProUGUI killPoints;

//     private void OnTriggerEnter(Collider other)
//     {
//         if (other.CompareTag("Enemy1"))
//         {
//             totalScore += 1;
//         }
//         else if (other.CompareTag("Enemy2"))
//         {
//             totalScore += 3;
//         }
//         else if (other.CompareTag("Enemy3"))
//         {
//             totalScore += 5;
//         }
//         else if (other.CompareTag("Enemy4"))
//         {
//             totalScore += 10;
//         }
//         else
//         {
//             return;
//         }

//         killPoints.text = "KillPoints: " + totalScore.ToString();
//         Debug.Log(totalScore);
//         Destroy(other.gameObject);
//     }
// }
