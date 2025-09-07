using UnityEngine;
using Mirror;

[RequireComponent(typeof(Rigidbody2D))]
public class Square : NetworkBehaviour
{
    public string username;

    public float moveSpeed = 5f;
    private Rigidbody2D rb;

    public GameObject fireballPrefab;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isLocalPlayer) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector2 move = new Vector2(h, v) * moveSpeed;

        rb.linearVelocity = move;

        if (Input.GetMouseButtonDown(0))
        {
            Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 direction = mouseWorldPos - (Vector2)transform.position;
            CmdShootFireball(direction);

            Debug.Log("shot correctly");
        }
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();

        // Find the main camera
        Camera mainCam = GameObject.Find("Main Camera").GetComponent<Camera>();
        if (mainCam != null)
        {
            CameraFollow followScript = mainCam.GetComponent<CameraFollow>();
            if (followScript != null)
            {
                followScript.target = this.transform;
            }
        }

    }

    [Command]
    void CmdShootFireball(Vector2 direction)
    {
        GameObject fireball = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
        fireball.GetComponent<FireballController>().Initialize(direction);
        NetworkServer.Spawn(fireball);
    }
}
