using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Animator doorAnimator;

    public void OpenDoor()
    {
        doorAnimator.SetTrigger("OpenDoor");
    }
}