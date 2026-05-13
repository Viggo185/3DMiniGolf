using UnityEngine;

public class BoostPad : MonoBehaviour
{
    public float boostForce = 15f;
    public Vector3 boostDirection = Vector3.forward;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            // Reset velocity slightly for consistency
            rb.linearVelocity = Vector3.zero;

            // Apply boost
            Vector3 direction = transform.forward; // uses pad direction
            rb.AddForce(direction * boostForce, ForceMode.Impulse);
        }
    }
}