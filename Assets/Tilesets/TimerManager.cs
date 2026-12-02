using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    public TMP_Text timerText;
    public TMP_Text slopeNumber;

    public GameObject skier;
    private PlayerControls playerControls;
    private float elapsedTime;
    private bool timerRunning = true;

    void Start()
    {
        playerControls = skier.GetComponent<PlayerControls>();
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        string slope = "SLOPE " + sceneIndex.ToString();
        slopeNumber.text = slope;
    }

    void Update()
    {
        //When the hasStarted bool is false, return is executed
        //This kills any other code in the Update() function until the next frame
        if (!playerControls.hasStarted)
        {
            return;
        }

        if (timerRunning)
        {
            elapsedTime += Time.deltaTime;

            int minutes = Mathf.FloorToInt(elapsedTime / 60f);

            int seconds = Mathf.FloorToInt(elapsedTime % 60f);

            string formattedTime = string.Format(" TIME {0:00}:{1:00}", minutes, seconds);
            timerText.text = formattedTime;
        }
    }
    public void StopTimer()
    {
        timerRunning = false;
    }
}