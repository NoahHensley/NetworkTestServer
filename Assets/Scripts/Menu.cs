using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using Mirror;

public class Menu : MonoBehaviour
{
    public GameObject mainCanvas;
    public GameObject credsCanvas;

    public TextMeshProUGUI usernameField;
    public TextMeshProUGUI passwordField;
    public TextMeshProUGUI feedbackText;

    void Start()
    {
        // 1) Start client if not already active
        if (!NetworkClient.active)
            NetworkManager.singleton.StartClient();

        // 2) Register to receive login responses
        NetworkClient.RegisterHandler<LoginResponseMessage>(OnLoginResponse);
    }

    /// <summary>
    /// Called by the Login button.
    /// </summary>
    public void OnLoginSubmit()
    {
        Debug.Log(usernameField.text);
        Debug.Log(passwordField.text);
        Debug.Log("checkpoint 1");

        var msg = new LoginRequestMessage
        {
            username = usernameField.text,
            password = passwordField.text
        };
        NetworkClient.Send(msg);
    }

    void OnLoginResponse(LoginResponseMessage msg)
    {
        
        if (msg.success)
        {
            feedbackText.text = "Login successful!";
            if (!NetworkClient.ready)
                NetworkClient.Ready();
            // Transition to GameScene
            NetworkManager.singleton.ClientChangeScene("GameScene");
        }
        else
        {
            feedbackText.text = $"Login failed: {msg.message}";
        }
    }

    public void EnterCreds()
    {
        mainCanvas.SetActive(false);
        credsCanvas.SetActive(true);
    }

    /**
    public void EnterGame()
    {
        SceneManager.LoadScene("GameScene");
    }
    **/
}
