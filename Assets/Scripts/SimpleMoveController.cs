using UnityEngine;

public class SimpleMoveController : MonoBehaviour
{
    public CharacterController controller;
    public float speed = 6f;
    public float turnSpeed = 100f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Xoay nhân vật
        float horizontal = Input.GetAxis("Horizontal");
        transform.Rotate(0, horizontal * turnSpeed * Time.deltaTime, 0);

        // Di chuyển tới lui
        float vertical = Input.GetAxis("Vertical");
        Vector3 forward = transform.TransformDirection(Vector3.forward);

        // SimpleMove tự động xử lý trọng lực (Gravity)
        controller.SimpleMove(forward * vertical * speed);
    }

    // Sức đẩy của nhân vật
    public float pushPower = 2.0f;

    // Hàm này tự động chạy khi CharacterController va chạm với vật khác
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 1. Kiểm tra xem vật bị va chạm có Rigidbody không
        Rigidbody body = hit.collider.attachedRigidbody;

        // 2. Nếu không có Rigidbody hoặc vật đó là Kinematic (không chịu lực) -> Bỏ qua
        if (body == null || body.isKinematic)
        {
            return;
        }

        // 3. Không đẩy vật ở dưới chân (tránh việc đứng lên quả bóng làm nó bay mất)
        if (hit.moveDirection.y < -0.3f)
        {
            return;
        }

        // 4. Tính toán hướng đẩy (chỉ đẩy theo phương ngang x, z)
        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0, hit.moveDirection.z);

        // 5. Áp dụng vận tốc cho vật thể
        body.velocity = pushDir * pushPower;
    }
}