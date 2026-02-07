using UnityEngine;

public class CollisionTest : MonoBehaviour
{
    // Xử lý va chạm vật lý (đẩy nhau)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Va chạm với: " + collision.gameObject.name);
        // Đổi màu khi va chạm
        GetComponent<SpriteRenderer>().color = Color.red;
    }

    // Xử lý đi xuyên qua (ăn coin, check point)
    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Đi qua Trigger: " + other.gameObject.name);
        Destroy(other.gameObject); // Ăn xong thì hủy vật thể
    }
}