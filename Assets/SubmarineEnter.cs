using UnityEngine;
using UnityEngine.InputSystem;

public class SubmarineSeatController : MonoBehaviour
{
    [Header("Input Actions")]
    public InputActionProperty enterSub;

    [Header("References")]
    public GameObject xrRig;          // XR Origin (player rig)
    public Transform seatPosition;    // Empty transform inside submarine

    private bool inSub = false;
    private Transform cameraTransform;
    private Vector3 localOffset;
    private Transform seatAnchor;

    void Start()
    {
        cameraTransform = xrRig.GetComponentInChildren<Camera>().transform;

        // Create an anchor for rig movement inside sub
        seatAnchor = new GameObject("SeatAnchor").transform;
        seatAnchor.SetParent(seatPosition);
        seatAnchor.localPosition = Vector3.zero;
        seatAnchor.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if (enterSub.action.WasPressedThisFrame())
        {
            if (!inSub)
                EnterSubmarine();
            else
                ExitSubmarine();
        }

        // If inside submarine, make rig follow the moving anchor (but not as a child)
        if (inSub)
        {
            xrRig.transform.position = seatAnchor.TransformPoint(localOffset);
            xrRig.transform.rotation = seatAnchor.rotation;
        }
    }

    private void EnterSubmarine()
    {
        // Offset between rig and camera, so player view aligns perfectly
        Vector3 cameraOffset = xrRig.transform.position - cameraTransform.position;

        // Calculate local offset relative to seatAnchor
        localOffset = seatAnchor.InverseTransformPoint(seatPosition.position + cameraOffset);

        inSub = true;
        Debug.Log("✅ Player entered submarine and locked to seat anchor.");
    }

    private void ExitSubmarine()
    {
        inSub = false;
        Debug.Log("🚪 Player exited submarine.");
    }
}
