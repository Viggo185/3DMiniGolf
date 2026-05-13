// Hole.cs - change Awake to Start so WinManager.Instance is guaranteed ready
using UnityEngine;

public class Hole : MonoBehaviour
{
    private AudioManager audioManager;

    private void Start() // <-- changed from Awake to Start
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            AudioManager.Instance.PlaySFX(audioManager.holeSound);

            BallController ballController = other.GetComponent<BallController>();

            if (ballController == null)
            {
                Debug.LogError("BallController missing!");
                return;
            }

            if (WinManager.Instance == null)
            {
                Debug.LogError("WinManager not found in scene!");
                return;
            }

            WinManager.Instance.ShowWin(ballController.shots);
            ballController.enabled = false;
        }
    }
}