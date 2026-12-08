using UnityEngine;
using TMPro;

public class ItemCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private int totalItems = 4;
    private int collectedCount = 0;

    void Start()
    {
        UpdateLabel();
    }

    public void CollectItem()
    {
        collectedCount = Mathf.Min(collectedCount + 1, totalItems);
        UpdateLabel();
    }

    private void UpdateLabel()
    {
        counterText.text = $"Items found: {collectedCount}/{totalItems}";
    }
}
