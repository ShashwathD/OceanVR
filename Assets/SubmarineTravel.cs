using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DistantLands
{
    public class SubmarineTravel : MonoBehaviour
    {


    public Transform objectToMove;
    public float moveSpeed = 5f;
    public float turnSpeed = 5f;

    [Tooltip("Input Action Reference to the button that resumes movement while at a checkpoint.")]
    public InputActionReference continueAction;

    [Tooltip("Tag used to mark checkpoint waypoints.")]
    public string checkpointTag = "Checkpoint";

    private Transform target;
    private int progress;
    private List<Transform> waypoints;
    private bool isPaused = false;
    private bool finished = false;


        // Start is called before the first frame update
        void Start()
        {

            waypoints = GetComponentsInChildren<Transform>().ToList();
            waypoints.Remove(transform);

            // Ensure we have at least one waypoint
            if (waypoints == null || waypoints.Count == 0)
            {
                Debug.LogWarning("No waypoints found for SubmarineTravel.");
                enabled = false;
                return;
            }

            progress = 0;
            target = waypoints[progress];

            // If the first waypoint is a checkpoint, pause immediately until button press
            if (target != null && target.CompareTag(checkpointTag))
            {
                PauseAtCheckpoint();
            }

        }

        // Update is called once per frame
        void Update()
        {

            if (finished || isPaused || target == null)
                return;

            objectToMove.position += objectToMove.forward * moveSpeed * Time.deltaTime;
            objectToMove.rotation = Quaternion.RotateTowards(objectToMove.rotation, Quaternion.LookRotation(target.position - objectToMove.position, Vector3.up), turnSpeed * Time.deltaTime);

            if (Vector3.Distance(objectToMove.position, target.position) < moveSpeed * Time.deltaTime * 60f)
                NextPoint();

        }


        public void NextPoint()
        {

            // Move to next waypoint. Stop at end (no looping).
            progress++;

            if (progress >= waypoints.Count)
            {
                // Reached final waypoint
                finished = true;
                target = null;
                return;
            }

            target = waypoints[progress];

            // If the next point is tagged as a checkpoint, pause movement until input.
            if (target != null && target.CompareTag(checkpointTag))
            {
                PauseAtCheckpoint();
            }


        }

        private void PauseAtCheckpoint()
        {
            isPaused = true;
            // Enable the input action so we can listen for continue presses at runtime
            if (continueAction != null && continueAction.action != null)
            {
                continueAction.action.Enable();
            }
            Debug.Log("Submarine paused at checkpoint. Awaiting input to continue.");
        }

        private void ResumeFromCheckpoint()
        {
            isPaused = false;
            if (continueAction != null && continueAction.action != null)
            {
                continueAction.action.Disable();
            }
            Debug.Log("Submarine resumed from checkpoint.");
        }



        private void OnDrawGizmos()
        {


            for (int i = 0; i < transform.childCount; i++)
            {

                if (!transform.GetChild(i))
                    continue;

                Transform j = transform.GetChild(i);

                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(j.position, 0.5f);

                if (i < transform.childCount - 1)
                    Gizmos.DrawLine(j.position, transform.GetChild(i + 1).position);
                else
                    Gizmos.DrawLine(j.position, transform.GetChild(0).position);

            }
        }

        private void OnEnable()
        {
            if (continueAction != null && continueAction.action != null)
            {
                continueAction.action.performed += OnContinuePerformed;
                // Start disabled; will be enabled when paused
                continueAction.action.Disable();
            }
        }

        private void OnDisable()
        {
            if (continueAction != null && continueAction.action != null)
            {
                continueAction.action.performed -= OnContinuePerformed;
                continueAction.action.Disable();
            }
        }

        private void OnContinuePerformed(InputAction.CallbackContext ctx)
        {
            // When the action is triggered, resume movement
            if (isPaused)
                ResumeFromCheckpoint();
        }
    }
}