using UnityEngine;
using TMPro; // Optional: Remove if not using TextMeshPro

public class BowlingManager : MonoBehaviour
{
    [Header("Core References")]
    public PitchMarker pitchMarker;
    public AccuracyBar accuracyBar;
    public GameObject ballPrefab;

    [Header("Bowler & Positions")]
    public GameObject bowlerObject;   // The 3D Character
    public Transform handSpawnPos;    // The Empty Child object near hand
    public Transform standPosLeft;    // Marker Left of Stumps
    public Transform standPosRight;   // Marker Right of Stumps

    [Header("UI Feedback")]
    public TextMeshProUGUI feedbackText;

    [Header("Bowling Config")]
    public float fastBowlingTime = 0.5f; // Lower = Faster
    public float spinBowlingTime = 0.9f;

    [Header("Force Config")]
    public float maxSwingForce = 10f;
    public float maxSpinForce = 5f;

    // Internal State
    private float directionMultiplier = 1f; // 1 = Outswing/LegSpin, -1 = Inswing/OffSpin
    private string currentMode = "Swing";
    private bool hasBowled = false;

    void Start()
    {
        // Default to Left Side
        SetBowlerSideLeft();
    }

    void Update()
    {
        // 1. STOP BAR
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (accuracyBar.isMoving) accuracyBar.StopAndCheck();
        }

        // 2. BOWL
        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (!accuracyBar.isMoving && !hasBowled)
            {
                ReleaseBall();
                hasBowled = true;
            }
        }

        // 3. DIRECTION (Left/Right Arrow)
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            directionMultiplier = -1f;
            if (feedbackText) feedbackText.text = "Aiming: IN / OFF";
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            directionMultiplier = 1f;
            if (feedbackText) feedbackText.text = "Aiming: OUT / LEG";
        }
    }

    // --- BUTTON FUNCTIONS ---
    public void SetBowlerSideLeft()
    {
        bowlerObject.transform.position = standPosLeft.position;
        bowlerObject.transform.rotation = standPosLeft.rotation;
    }

    public void SetBowlerSideRight()
    {
        bowlerObject.transform.position = standPosRight.position;
        bowlerObject.transform.rotation = standPosRight.rotation;
    }

    public void SelectSwing() { currentMode = "Swing"; }
    public void SelectSpin() { currentMode = "Spin"; }
    // ------------------------

    void ReleaseBall()
    {
        // Spawn from the Hand (which has moved with the bowler)
        GameObject ballObj = Instantiate(ballPrefab, handSpawnPos.position, Quaternion.identity);
        BowlingBall ballScript = ballObj.GetComponent<BowlingBall>();

        float accuracy = accuracyBar.currentAccuracy;
        float finalTime = 0f;

        // SPEED LOGIC
        if (currentMode == "Swing") finalTime = fastBowlingTime;
        else finalTime = spinBowlingTime;

        // "RUSHED THROW" Mechanic: Bad accuracy = Faster but wilder
        if (accuracy < 0.5f) finalTime -= 0.05f;

        // FORCE LOGIC
        float finalSwing = 0f;
        float finalSpin = 0f;

        if (currentMode == "Swing")
        {
            // Swing uses Air Force, very little ground spin
            finalSwing = (maxSwingForce * directionMultiplier);
            finalSpin = (1f * directionMultiplier) * accuracy;
        }
        else if (currentMode == "Spin")
        {
            // Spin uses Zero Air Force, High ground spin
            finalSwing = 0f;
            finalSpin = (maxSpinForce * directionMultiplier) * accuracy;
        }

        ballScript.airSwingForce = finalSwing;
        ballScript.groundSpinForce = finalSpin;

        ballScript.InitializeThrow(pitchMarker.transform.position, finalTime, accuracy);

        Invoke("ResetGame", 5f);
    }

    void ResetGame()
    {
        hasBowled = false;
        accuracyBar.ResetBar();
        if (feedbackText) feedbackText.text = "Ready";
    }
}