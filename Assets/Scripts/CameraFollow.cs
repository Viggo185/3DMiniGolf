using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 10f;
    public float height = 5f;
    public float rotationSpeed = 100f;

    private float currentAngle = 0f;

    void LateUpdate()
    {
        if (target == null) return;

        // Rotate camera with arrow keys
        if (Input.GetKey(KeyCode.RightArrow))
        {
            currentAngle += rotationSpeed * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            currentAngle -= rotationSpeed * Time.deltaTime;
        }

        // Convert angle to position
        float rad = currentAngle * Mathf.Deg2Rad;

        float x = target.position.x + Mathf.Sin(rad) * distance;
        float z = target.position.z - Mathf.Cos(rad) * distance;

        Vector3 position = new Vector3(x, target.position.y + height, z);

        transform.position = position;
        transform.LookAt(target);
    }
}