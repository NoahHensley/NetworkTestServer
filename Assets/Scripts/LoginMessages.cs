using Mirror;

/// <summary>
/// Sent from client to server with the username/password pair.
/// </summary>
public struct LoginRequestMessage : NetworkMessage
{
    public string username;
    public string password;
}

/// <summary>
/// Sent from server to client indicating success/failure and an optional message.
/// </summary>
public struct LoginResponseMessage : NetworkMessage
{
    public bool success;
    public string message;
}
