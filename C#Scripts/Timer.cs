using UnityEngine;
using TMPro;

public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;

    private float elapsedTime = 0f;

    void Update()
    {
        // Increase time
        elapsedTime += Time.deltaTime;

        // Convert into minutes:seconds
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);

        // Update text (MM:SS format)
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
