using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject mainCanvas;
    public GameObject credsCanvas;

    public void EnterCreds()
    {
        mainCanvas.SetActive(false);
        credsCanvas.SetActive(true);
    }

    public void EnterGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}
