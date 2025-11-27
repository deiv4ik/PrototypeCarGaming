using UnityEngine;

public class BusController : MonoBehaviour
{
    private float speed = 15.0f;
    void Start()
    {
        
    }
    void Update()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}
