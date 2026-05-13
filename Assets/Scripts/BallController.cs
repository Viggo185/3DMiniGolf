using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework;



public class BallController : MonoBehaviour
{
    public float minVelocity = 0f;
    public float maxPower = 20f;
    private float currentPower = 0f;
    private float chargeTime = 0f;
    public int shots = 0;
    public TMP_Text shotsText;
    public Vector3 lastSafePosition;
    public Vector3 lastShotPosition;

    private float resetCooldown = 0.5f;
    private float lastResetTime = -10f;
    private bool isBallStopped = true;
    public Rigidbody rb;
    public LineRenderer line;
    private bool isCharging = false;
    public Image powerBar;
    public Transform spawnPoint;
    
    public Camera cam;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        line = GetComponent<LineRenderer>();
        cam = Camera.main;
        lastSafePosition = transform.position;
        lastShotPosition = transform.position;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    

    void Update()
    {
    // ALWAYS allow reset (even while moving)
        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetBall();
            AddPenalty();
            return; // stop further processing this frame
        }

        // Fall detection ALWAYS works
        if (transform.position.y < -2f)
        {
            ResetBall();
            AddPenalty();
            return; // stop further processing this frame
        }
        float speed = rb.linearVelocity.magnitude;

    // Ball moving
        if (speed > 0.1f)
        {
            isBallStopped = false;
            line.enabled = false;

            isCharging = false;
            powerBar.fillAmount = 0f;
            return;
        }

    // Ball has stopped
        if (!isBallStopped)
        {
            isBallStopped = true;
        }

        line.enabled = !isCharging;

        if (!isCharging)
        {
            AimLine();
        }

        if (isBallStopped && Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            chargeTime = 0f;
        }

        if (isCharging)
        {
            chargeTime += Time.deltaTime * 1.5f;

            float t = Mathf.PingPong(chargeTime, 1f);
            currentPower = t * maxPower;

            float percent = currentPower / maxPower;
            powerBar.fillAmount = percent;
            powerBar.color = Color.Lerp(Color.green, Color.red, percent);
        }

        if (isBallStopped && Input.GetMouseButtonUp(0))
        {
            isCharging = false;
            ShootBall();
        }
    }

    void AimLine()
    {
        Vector3 direction = cam.transform.forward;
        direction.y = 0;
        direction.Normalize();

        Vector3 start = transform.position + direction * 0.1f;
        Vector3 end = start + direction * 0.5f;

        line.SetPosition(0, start);
        line.SetPosition(1, end);
    }
    AudioManager audioManager;
    private void Awake()
    {
        audioManager = GameObject.FindWithTag("Audio").GetComponent<AudioManager>();
    }
    public void ShootBall()
    {
        powerBar.fillAmount = 0f; 
        lastShotPosition = transform.position;

        //Use camera direction instead of mouse
        Vector3 direction = cam.transform.forward;
        direction.y = 0;
        direction.Normalize();

        rb.AddForce(direction * currentPower, ForceMode.Impulse);
        audioManager.PlaySFX(audioManager.hitSound);

        shots++;
        shotsText.text = "Shots: " + shots;
    }

    public void ResetBall()
    {
        // prevent double reset
        if (Time.time < lastResetTime + resetCooldown)
            return;

        lastResetTime = Time.time;

        Debug.Log("Reset!");

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;
        transform.position = lastShotPosition;
        rb.isKinematic = false;

        rb.Sleep();
    }

    public void AddPenalty()
    {
        shots++;
        shotsText.text = "Shots: " + shots;
    }
    void OnCollisionEnter(Collision collision)
    {
        rb.linearVelocity *= 0.92f;
    }
    void FixedUpdate()
    {
        if (rb.linearVelocity.magnitude < 0.05f)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}