using UnityEngine;

public class ForceTest3D : MonoBehaviour
{
    public float forceAmount = 500f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Đẩy vật lên trên
            rb.AddForce(Vector3.up * forceAmount);
        }
    }
}