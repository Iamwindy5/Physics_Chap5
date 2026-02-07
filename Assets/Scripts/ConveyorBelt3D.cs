using UnityEngine;

public class BetterConveyor : MonoBehaviour
{
    public float speed = 3.0f; // Tốc độ băng chuyền
    public Vector3 direction = Vector3.forward; // Hướng đẩy (mặc định là trục Z)

    // Dùng OnTriggerStay để xử lý liên tục khi vật nằm trong vùng Trigger
    void OnTriggerStay(Collider other)
    {
        // CASE 1: Xử lý cho Player (CharacterController)
        CharacterController character = other.GetComponent<CharacterController>();
        if (character != null)
        {
            // Move: Di chuyển nhân vật theo hướng băng chuyền
            // Time.deltaTime giúp di chuyển mượt theo thời gian thực
            character.Move(direction * speed * Time.deltaTime);
        }

        // CASE 2: Xử lý cho Vật thể vật lý (Rigidbody)
        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null && !rb.isKinematic)
        {
            // MovePosition: Dịch chuyển vị trí vật lý an toàn
            // Lấy vị trí hiện tại + hướng * tốc độ
            Vector3 newPos = rb.position + (direction * speed * Time.deltaTime);
            rb.MovePosition(newPos);
        }
    }
}