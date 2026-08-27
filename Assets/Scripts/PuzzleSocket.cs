//using UnityEngine;
//using UnityEngine.XR.Interaction.Toolkit;

//public class PuzzleSocket : MonoBehaviour
//{
//    public PuzzleManager puzzleManager;

//    private XRSocketInteractor socket;
//    private bool completed = false;

//    private void Awake()
//    {
//        socket = GetComponent<XRSocketInteractor>();
//    }

//    private void OnEnable()
//    {
//        if (socket != null)
//            socket.selectEntered.AddListener(ObjectPlaced);
//    }

//    private void OnDisable()
//    {
//        if (socket != null)
//            socket.selectEntered.RemoveListener(ObjectPlaced);
//    }

//    private void ObjectPlaced(SelectEnterEventArgs args)
//    {
//        if (completed)
//            return;

//        completed = true;

//        GameObject placedObject =
//            args.interactableObject.transform.gameObject;

//        string objectName =
//            placedObject.name.Replace("(Clone)", "").Trim();

//        if (puzzleManager != null)
//        {
//            puzzleManager.ObjectPlaced(objectName);
//        }

//        Debug.Log(objectName + " PLACED");
//    }
//}


using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public class PuzzleSocket : MonoBehaviour
{
    public PuzzleManager puzzleManager;

    [Header("This Socket Text")]
    public TMP_Text placedObjectText;

    [Header("Other Placement Texts")]
    public TMP_Text otherText1;
    public TMP_Text otherText2;

    private XRSocketInteractor socket;
    private bool completed = false;

    private void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
    }

    private void OnEnable()
    {
        if (socket != null)
            socket.selectEntered.AddListener(ObjectPlaced);
    }

    private void OnDisable()
    {
        if (socket != null)
            socket.selectEntered.RemoveListener(ObjectPlaced);
    }

    private void ObjectPlaced(SelectEnterEventArgs args)
    {
        if (completed)
            return;

        completed = true;

        // Hide the previous placement messages
        if (otherText1 != null)
            otherText1.text = "";

        if (otherText2 != null)
            otherText2.text = "";

        // Get placed object
        GameObject placedObject =
            args.interactableObject.transform.gameObject;

        string objectName =
            placedObject.name.Replace("(Clone)", "").Trim();

        // Display this object's name
        if (placedObjectText != null)
        {
            placedObjectText.text =
                objectName.ToUpper() + " PLACED";
        }

        // Tell PuzzleManager
        if (puzzleManager != null)
        {
            puzzleManager.ObjectPlaced();
        }

        Debug.Log(objectName + " PLACED");
    }
}