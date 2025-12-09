using UnityEngine;

public class BowlingBall : MonoBehaviour
{
    private Rigidbody rb;
    private bool hasBounced = false;

    [Header("Ball Properties")]
    public float airSwingForce = 0f;
    public float groundSpinForce = 0f;

    [Header("Late Swing Settings")]
    [Range(0f, 0.9f)]
    public float startSwingAt = 0.6f; // 60% straight, 40% swing

    private float timer = 0f;
    private float totalFlightTime = 0f;
    private float activeSwingDuration = 0f;
    private float throwAccuracy;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void InitializeThrow(Vector3 targetPos, float flightTime, float accuracy)
    {
        throwAccuracy = accuracy;
        timer = 0f;
        totalFlightTime = flightTime;
        hasBounced = false;

        // Calculate Swing Duration
        activeSwingDuration = flightTime * (1f - startSwingAt);

        // 1. Accuracy Error
        float error = Random.Range(-0.3f, 0.3f) * (1f - accuracy);
        targetPos.x += error;
        targetPos.x = Mathf.Clamp(targetPos.x, -1.2f, 1.2f);

        // 2. SWING COMPENSATION
        // We calculate how much the Force will push the ball
        if (airSwingForce != 0)
        {
            float acceleration = airSwingForce / rb.mass;
            float drift = 0.5f * acceleration * (activeSwingDuration * activeSwingDuration);

            // If Force is Positive (Right), Drift is Positive.
            // We Subtract Drift to aim Left.
            targetPos.x -= drift;
        }

        // 3. Launch
        Vector3 initialVelocity = CalculateProjectileVelocity(transform.position, targetPos, flightTime);

        // Use 'velocity' for Unity 2022 and older. 'linearVelocity' for Unity 6.
        rb.linearVelocity = initialVelocity;
    }

    Vector3 CalculateProjectileVelocity(Vector3 origin, Vector3 target, float time)
    {
        Vector3 distance = target - origin;
        float velocityX = distance.x / time;
        float velocityZ = Mathf.Abs(distance.z) / time; // Force Forward
        float velocityY = (distance.y - (0.5f * Physics.gravity.y * time * time)) / time;
        return new Vector3(velocityX, velocityY, velocityZ);
    }

    void FixedUpdate()
    {
        if (!hasBounced)
        {
            timer += Time.fixedDeltaTime;
            float activationTime = totalFlightTime * startSwingAt;

            if (timer > activationTime && airSwingForce != 0)
            {
                Vector3 forwardFlat = rb.linearVelocity;
                forwardFlat.y = 0;
                forwardFlat.Normalize();

                // --- FIX IS HERE ---
                // We use Cross(Up, Forward) to get RIGHT.
                // Previous code used Cross(Forward, Up) which is LEFT.
                Vector3 curveDir = Vector3.Cross(Vector3.up, forwardFlat);

                rb.AddForce(curveDir * airSwingForce, ForceMode.Force);
            }
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pitch"))
        {
            hasBounced = true;
            Vector3 v = rb.linearVelocity;

            float turnAmount = groundSpinForce * throwAccuracy;
            v.x += turnAmount;

            v.x *= 0.9f;
            v.z *= 0.9f;

            rb.linearVelocity = v;
        }
    }
}