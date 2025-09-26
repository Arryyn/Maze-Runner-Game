
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ButtonController : MonoBehaviour
{
    public Button myButton;
    public void PlayGame()
    {
        TextMeshProUGUI ButtonText = myButton.GetComponentInChildren<TextMeshProUGUI>();
        if (ButtonText.text == "Play" || ButtonText.text == "Try Again")
        {
            SceneManager.LoadScene("GameScene");
        }
    }
}
