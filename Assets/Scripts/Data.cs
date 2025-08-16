using UnityEngine;
using Mirror;

public class Data : MonoBehaviour
{
    void Start()
    {
        if (Application.isBatchMode)
        {
            Debug.Log("Starting headless server...");
            NetworkManager.singleton.StartServer();
        }
    }
}
