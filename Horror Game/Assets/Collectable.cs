using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider))]
public class Collectable : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;

    [Header("Pickup & UI")]
    [SerializeField] ItemCounterUI itemCounter;
    [SerializeField] private float pickupRange = 3.5f;
    [SerializeField] private string playerTag = "Player";

    private Transform playerTransform;
    private bool collected = false;

    private void Awake()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag(playerTag);
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        if (itemCounter == null)
        {
            Debug.LogWarning("ItemCounterUI reference is not set in the inspector.");
        }
    }

    private void OnEnable()
    {
        if (interactAction != null && interactAction.action != null)
        {
            interactAction.action.Enable();
        }
    }


    private void Update()
    {
        if (collected || playerTransform == null || interactAction == null || interactAction.action == null)
        {
            return;
        }

        bool interactTriggered = interactAction.action.WasPerformedThisFrame();
        if (!interactTriggered)
        {
            return;
        }

        Vector2 cubeXZ = new Vector2(transform.position.x, transform.position.z);
        Vector2 playerXZ = new Vector2(playerTransform.position.x, playerTransform.position.z);

        if (Vector2.Distance(cubeXZ, playerXZ) <= pickupRange)
        {
            collected = true;
            itemCounter.CollectItem();
            gameObject.SetActive(false);
        }
    }

}