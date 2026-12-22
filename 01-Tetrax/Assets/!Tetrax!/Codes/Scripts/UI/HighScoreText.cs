using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class HighScoreText : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<TMP_Text>().text = "Highscore: " + PlayerPrefs.GetInt("HighScore", 0);
    }
}
