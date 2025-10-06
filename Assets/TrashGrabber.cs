using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TrashGrabber : MonoBehaviour
{
    [Header("Controller & Input")]
    public Transform controllerTransform; // the transform to raycast from and parent grabbed objects to
    public float rayDistance = 5f;
    public LayerMask rayLayerMask = ~0;

    [Tooltip("Action to pick up / release objects (e.g. trigger)")]
    public InputActionReference grabAction;

    [Tooltip("Action to destroy held object (e.g. grip)")]
    public InputActionReference destroyAction;

    [System.Serializable]
    public class CoralTarget
    {
        public Renderer coralRenderer;
        public Material restoredMaterial;
        [HideInInspector] public Material originalMaterial;
    }

    [Header("Coral & Sphere Targets")]
    public CoralTarget[] coralTargets;
    public Renderer trashSphereRenderer;
    public Material cleanAreaMaterial;

    [Header("Behavior")]
    public string trashTag = "Trash";

    // runtime
    private GameObject currentPointed;
    private GameObject heldObject;
    private Rigidbody heldRb;
    private Transform heldOriginalParent;

    void Start()
    {
        // store originals
        foreach (var ct in coralTargets)
        {
            if (ct != null && ct.coralRenderer != null)
                ct.originalMaterial = ct.coralRenderer.sharedMaterial;
        }
    }

    void OnEnable()
    {
        if (grabAction != null && grabAction.action != null)
        {
            grabAction.action.performed += OnGrabPerformed;
            grabAction.action.canceled += OnGrabCanceled;
            grabAction.action.Enable();
        }

        if (destroyAction != null && destroyAction.action != null)
        {
            destroyAction.action.performed += OnDestroyPerformed;
            destroyAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (grabAction != null && grabAction.action != null)
        {
            grabAction.action.performed -= OnGrabPerformed;
            grabAction.action.canceled -= OnGrabCanceled;
            grabAction.action.Disable();
        }

        if (destroyAction != null && destroyAction.action != null)
        {
            destroyAction.action.performed -= OnDestroyPerformed;
            destroyAction.action.Disable();
        }
    }

    void Update()
    {
        if (controllerTransform == null)
            return;

        // Raycast to see what we're pointing at
        Ray r = new Ray(controllerTransform.position, controllerTransform.forward);
        RaycastHit hit;
        if (Physics.Raycast(r, out hit, rayDistance, rayLayerMask))
        {
            currentPointed = hit.collider.gameObject;
        }
        else
        {
            currentPointed = null;
        }
    }

    private void OnGrabPerformed(InputAction.CallbackContext ctx)
    {
        // if already holding, ignore (we'll handle release on canceled)
        if (heldObject != null)
            return;

        if (currentPointed == null)
            return;

        if (currentPointed.CompareTag(trashTag))
        {
            PickUp(currentPointed);
        }
    }

    private void OnGrabCanceled(InputAction.CallbackContext ctx)
    {
        // release if holding
        if (heldObject != null)
        {
            DropHeld();
        }
    }

    private void OnDestroyPerformed(InputAction.CallbackContext ctx)
    {
        if (heldObject != null)
        {
            Destroy(heldObject);
            heldObject = null;
            heldRb = null;

            CheckAllTrashCleared();
        }
    }

    private void PickUp(GameObject obj)
    {
        heldObject = obj;
        heldOriginalParent = obj.transform.parent;
        heldRb = obj.GetComponent<Rigidbody>();
        if (heldRb != null)
        {
            heldRb.isKinematic = true;
            heldRb.useGravity = false;
        }
        // parent to controller so it follows
        obj.transform.SetParent(controllerTransform, true);
    }

    private void DropHeld()
    {
        if (heldObject == null)
            return;

        // unparent
        heldObject.transform.SetParent(heldOriginalParent, true);
        if (heldRb != null)
        {
            heldRb.isKinematic = false;
            heldRb.useGravity = true;
        }

        heldObject = null;
        heldRb = null;
    }

    private void CheckAllTrashCleared()
    {
        var remaining = GameObject.FindGameObjectsWithTag(trashTag);
        if (remaining == null || remaining.Length == 0)
        {
            OnAllTrashCleared();
        }
    }

    private void OnAllTrashCleared()
    {
        Debug.Log("All trash cleared - restoring corals and cleaning sphere material.");

        // change coral materials
        foreach (var ct in coralTargets)
        {
            if (ct != null && ct.coralRenderer != null && ct.restoredMaterial != null)
            {
                ct.coralRenderer.material = ct.restoredMaterial;
            }
        }

        // change sphere material
        if (trashSphereRenderer != null && cleanAreaMaterial != null)
        {
            trashSphereRenderer.material = cleanAreaMaterial;
        }
    }
}
