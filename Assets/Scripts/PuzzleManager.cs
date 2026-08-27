using UnityEngine;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    [Header("Puzzle")]
    public int requiredObjects = 3;

    [Header("Door")]
    public Animator doorAnimator;

    [Header("Task Completed UI")]
    public GameObject taskCompletedUI;

    [Header("Completion Audio")]
    public AudioSource taskCompletedAudio;

    private int placedObjects = 0;
    private bool puzzleCompleted = false;

    private void Start()
    {
        // Task Completed must be hidden when the game starts
        if (taskCompletedUI != null)
        {
            taskCompletedUI.SetActive(false);
        }

        // Completion audio must NOT play at startup
        if (taskCompletedAudio != null)
        {
            taskCompletedAudio.Stop();
        }
    }

    public void ObjectPlaced()
    {
        // Don't count anything after puzzle is completed
        if (puzzleCompleted)
            return;

        placedObjects++;

        Debug.Log(
            "Objects Placed: " +
            placedObjects +
            "/" +
            requiredObjects
        );

        // Check if all objects are placed
        if (placedObjects >= requiredObjects)
        {
            CompleteTask();
        }
    }

    private void CompleteTask()
    {
        if (puzzleCompleted)
            return;

        puzzleCompleted = true;

        Debug.Log("===== TASK COMPLETED =====");

        // --------------------------------
        // 1. SHOW TASK COMPLETED UI
        // --------------------------------
        if (taskCompletedUI != null)
        {
            taskCompletedUI.SetActive(true);
        }
        else
        {
            Debug.LogError(
                "Task Completed UI is NOT assigned in PuzzleManager!"
            );
        }

        // --------------------------------
        // 2. PLAY COMPLETION AUDIO
        // --------------------------------
        if (taskCompletedAudio != null)
        {
            taskCompletedAudio.Play();
        }
        else
        {
            Debug.LogError(
                "Task Completed Audio is NOT assigned!"
            );
        }

        // --------------------------------
        // 3. OPEN DOOR
        // --------------------------------
        if (doorAnimator != null)
        {
            doorAnimator.SetTrigger("openDoor");
        }
        else
        {
            Debug.LogError(
                "Door Animator is NOT assigned!"
            );
        }
    }

    // --------------------------------
    // RESTART TASK BUTTON
    // --------------------------------
    public void RestartTask()
    {
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}