using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MyNetworkManager : NetworkManager
{
    public override void Awake()
    {
        base.Awake();
        onlineScene = string.Empty;
        DontDestroyOnLoad(this);
    }

    // Disable automatic player creation in the Inspector:
    // uncheck "Auto Create Player" on this component.

    /// <summary>
    /// Only spawn players when the server is in GameScene.
    /// </summary>
    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        // Only spawn in GameScene
        if (SceneManager.GetActiveScene().name != "GameScene")
        {
            Debug.Log("[NetworkManager] Blocking player spawn outside GameScene.");
            return;
        }

        Transform startPos = GetStartPosition();
        GameObject player = Instantiate(playerPrefab,
                                        startPos.position,
                                        startPos.rotation);
        NetworkServer.AddPlayerForConnection(conn, player);
    }

    public bool allowSceneSwitch = false;

    public override void OnClientConnect()
    {
        // connect, but don’t Ready() or switch
    }

    /**
    // Called whenever Mirror receives a SceneMessage
    public override void OnClientChangeScene(string newSceneName, SceneOperation op, bool customHandling)
    {
        if (!allowSceneSwitch)
        {
            Debug.LogWarning($"Blocked unauthorized scene load: {newSceneName}");
            return;
        }
        base.OnClientChangeScene(newSceneName, op, false);
    }
    **/

    // Call this from your Menu once login is successful
    public void UnlockSceneSwitch()
    {
        allowSceneSwitch = true;
    }

    public override void OnServerChangeScene(string newSceneName)
    {
        // Server changes scene, but don't call base method
        // This prevents clients from auto-loading the scene
        // SceneManager.LoadScene(newSceneName);
    }

    public override void OnClientChangeScene(string newSceneName, SceneOperation sceneOperation, bool customHandling)
    {
        // Suppress client scene change
        // You can leave this empty or handle it manually
    }

    public override void OnClientSceneChanged()
    {
        // Suppress client scene change
        // You can leave this empty or handle it manually
    }

}
