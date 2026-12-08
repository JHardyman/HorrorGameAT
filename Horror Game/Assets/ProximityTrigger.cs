using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.PS5;

public class ProximityTrigger : MonoBehaviour
{
    [Header("Distance Settings")]
    [SerializeField] private float minDistance = 0.5f;
    [SerializeField] private float maxDistance = 12f;
    [SerializeField] private float LowestVibrationIntensity = 0.1f;
    [SerializeField] private float HighestVibrationIntensity = 1f;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform objectTransform;

    DualSenseGamepad dualSenseGamepad;
    bool controllerDetected = false;
    bool inRange = false;


    private void Start()
    {

    }

    private void Update()
    {
        if (controllerDetected == false)
        {
            dualSenseGamepad = DualSenseGamepad.GetBySlotIndex(0);
            if (dualSenseGamepad != null)
            {
                controllerDetected = true;
                Debug.Log("DualSense controller detected");
                dualSenseGamepad.SetVibrationMode(VibrationMode.Compatible);
            }
            else
            {
                Debug.Log("No DualSense controller detected");
            }
        }

        if (inRange && playerTransform != null)
        {
            Transform origin = objectTransform != null ? objectTransform : transform;
            float distance = Vector3.Distance(origin.position, playerTransform.position);
            if (distance <= 3f)
            {
                dualSenseGamepad.SetMotorSpeeds(1f, 1f);
            }
            else if (distance <= 6f)
            {
                dualSenseGamepad.SetMotorSpeeds(0.5f, 0.5f);
            }
            else if (distance <= 9f)
            {
                dualSenseGamepad.SetMotorSpeeds(0.1f, 0.1f);
            }
        }
        else
        {
            dualSenseGamepad.SetMotorSpeeds(0, 0);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("player entered the range");
            dualSenseGamepad.SetVibrationMode(VibrationMode.Compatible);
            inRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("player exited the range");
            inRange = false;
        }
    }


}
