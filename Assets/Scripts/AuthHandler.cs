using System.Collections.Generic;
using System.IO;
using Mirror;
using UnityEngine;

public class AuthHandler : MonoBehaviour
{
    private Dictionary<string, string> credentials = new();
    private string filePath;

    public static AuthHandler Instance { get; private set; }
    public bool IsInitialized { get; private set; } = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        filePath = Path.Combine(Application.persistentDataPath, "users.txt");
        Debug.Log($"[AuthHandler] Credential file path: {filePath}");

        LoadCredentials();
        NetworkServer.RegisterHandler<LoginRequestMessage>(OnLoginRequest);

        IsInitialized = true;
    }

    void LoadCredentials()
    {
        if (!File.Exists(filePath)) return;

        foreach (var line in File.ReadAllLines(filePath))
        {
            var parts = line.Split(':');
            if (parts.Length == 2)
                credentials[parts[0]] = parts[1];
        }
    }

    void SaveCredentials()
    {
        using var writer = new StreamWriter(filePath);
        foreach (var kvp in credentials)
            writer.WriteLine($"{kvp.Key}:{kvp.Value}");
    }

    void OnLoginRequest(NetworkConnectionToClient conn, LoginRequestMessage msg)
    {
        bool success;
        string response;
        Debug.Log("checkpoint 2");

        if (credentials.ContainsKey(msg.username))
        {
            if (credentials[msg.username] == msg.password)
            {
                success = true;
                response = "Welcome back!";
            }
            else
            {
                success = false;
                response = "Incorrect password.";
            }
        }
        else
        {
            // New account
            credentials[msg.username] = msg.password;
            SaveCredentials();
            success = true;
            response = "Account created.";
        }

        Debug.Log("checkpoint 3");

        // Send login result
        conn.Send(new LoginResponseMessage
        {
            success = success,
            message = response
        });

        FindFirstObjectByType<MyNetworkManager>().allowSceneSwitch = true;

        Debug.Log("checkpoint 5");
    }
}
