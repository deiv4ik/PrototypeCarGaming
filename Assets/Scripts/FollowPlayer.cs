using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;
    void Start()
    {
        if (gameObject.name == "Main Camera" || gameObject.name == "Second Main Camera")
        {
            offset = new Vector3(0, 6, -9);
        }
        else if (gameObject.name == "Second Camera" || gameObject.name == "InsideCar2Camera")
        {
            offset = new Vector3(0, 2.1f, 0);
        }
    }

    void LateUpdate()
    {
        transform.position = player.transform.position + offset;
    }
}
