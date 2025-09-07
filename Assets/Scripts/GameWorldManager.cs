using Mirror;
using UnityEngine;

public class GameWorldManager : NetworkBehaviour
{
    public GameObject worldMapParent;

    /**
    public override void OnStartServer()
    {
        foreach (Transform child in worldMapParent.transform)
        {
            GameObject obj = Instantiate(child.gameObject, child.position, child.rotation);
            NetworkServer.Spawn(obj);
        }
    }
    **/

}
