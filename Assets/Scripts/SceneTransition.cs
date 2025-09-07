using Mirror;
using UnityEngine;
using System.Collections;

public class ServerSceneTransition : MonoBehaviour
{
    public string targetScene = "GameScene";

    void Start()
    {
        StartCoroutine(WaitForAuthThenTransition());
    }

    IEnumerator WaitForAuthThenTransition()
    {
        // Wait for AuthHandler
        while (AuthHandler.Instance == null || !AuthHandler.Instance.IsInitialized)
            yield return null;

        // Wait for NetworkManager to initialize
        while (NetworkManager.singleton == null)
        {
            Debug.Log("still null");
            yield return null;
        }

        Debug.Log("[ServerSceneTransition] Starting server...");
        NetworkManager.singleton.StartServer();

        // Optional: transition scene after server starts
        NetworkManager.singleton.ServerChangeScene(targetScene);
    }
}
