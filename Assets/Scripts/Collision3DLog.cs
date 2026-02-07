using UnityEngine;

public class Collision3DLog : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Đụng trúng vật cứng: " + collision.gameObject.name);
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Đi vào vùng Trigger: " + other.gameObject.name);
    }
}