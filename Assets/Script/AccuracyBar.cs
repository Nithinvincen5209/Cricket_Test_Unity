using UnityEngine;
using UnityEngine.UI;

public class AccuracyBar : MonoBehaviour
{
    public Slider accuracySlider;
    public float barSpeed = 2.0f;

    // Public variables so Manager can read them
    public float currentAccuracy = 0f;
    public bool isMoving = true;

    void Start()
    {
        ResetBar();
    }

    void Update()
    {
        // Only move if the Manager says we are in moving state
        if (isMoving)
        {
            accuracySlider.value = Mathf.PingPong(Time.time * barSpeed, 1f);
        }
    }

    // Called by BowlingManager when Space is pressed
    public void StopAndCheck()
    {
        isMoving = false;
        float val = accuracySlider.value;

        if (val > 0.45f && val < 0.55f) currentAccuracy = 1.0f; // Perfect
        else if (val > 0.3f && val < 0.7f) currentAccuracy = 0.75f; // Good
        else currentAccuracy = 0.2f; // Bad

        Debug.Log("Bar Stopped. Accuracy Value: " + currentAccuracy);
    }

    // Called by BowlingManager after the ball is dead
    public void ResetBar()
    {
        isMoving = true;
        currentAccuracy = 0f;
        if (accuracySlider != null) accuracySlider.value = 0f;
    }
}