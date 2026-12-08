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
            float distance = Vector3.Distance(transform.position, playerTransform.position);
            float t = Mathf.InverseLerp(minDistance, maxDistance, distance);
            float vibrationIntensity = Mathf.Lerp(HighestVibrationIntensity, LowestVibrationIntensity, t);
            dualSenseGamepad.SetMotorSpeeds(vibrationIntensity, vibrationIntensity);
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
