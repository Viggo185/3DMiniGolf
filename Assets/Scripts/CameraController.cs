using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform target;

    public float distance = 6f;
    public float rotationSpeed = 4f;

    public float minPitch = 5f;    // ❗ how far DOWN you can look (lower = more downward)
    public float maxPitch = 80f;   // how far UP you can look

    private float yaw = 0f;
    private float pitch = 30f;

    void LateUpdate()
    {
        if (Input.GetMouseButton(1))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            yaw += mouseX * rotationSpeed;
            pitch -= mouseY * rotationSpeed;

            
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = target.position + offset;

        transform.LookAt(target);
    }
}