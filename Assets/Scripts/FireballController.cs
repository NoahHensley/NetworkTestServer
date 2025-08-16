using UnityEngine;
using Mirror;

public class FireballController : NetworkBehaviour
{
    public float speed;
    public float lifetime;
    private Vector2 direction;

    private void Start()
    {
        if (isServer)
        {
            Invoke(nameof(SelfDestruct), lifetime);
        }
    }

    [Server]
    public void Initialize(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void Update()
    {
        if (isServer)
        {
            transform.position += (Vector3)(direction * speed * Time.deltaTime);
        }

        Debug.Log(transform.position);
    }

    [Server]
    void SelfDestruct()
    {
        NetworkServer.Destroy(gameObject);
    }
}
