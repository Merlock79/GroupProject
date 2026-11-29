using System.Collections.Generic;
using TMPro;
using UnityEngine;

public sealed class CheckpointUI : MonoBehaviour
{
    [SerializeField] private RectTransform slotsRoot;
    [SerializeField] private List<UnityEngine.UI.Image> slots;
    [SerializeField] private UnityEngine.UI.Image checkpointIcon;
    [SerializeField] private TMP_Text statusLabel;
    [SerializeField] private Color availableColor = new Color(1f, 0.72f, 0.16f);
    [SerializeField] private Color spentColor = new Color(0.12f, 0.16f, 0.23f);

    private int displayedCapacity = -1;
    private int displayedRemaining = -1;

    private void OnEnable()
    {
        displayedCapacity = -1;
        displayedRemaining = -1;
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        CheckpointManager manager = CheckpointManager.Instance;
        int capacity = manager != null ? manager.Capacity : 0;
        int remaining = manager != null ? manager.Remaining : 0;
        if (capacity == displayedCapacity && remaining == displayedRemaining) return;

        if (capacity != displayedCapacity)
        {
            while (slots.Count < capacity)
            {
                UnityEngine.UI.Image slot = Instantiate(slots[0], slotsRoot);
                slot.name = $"Slot{slots.Count + 1}";
                slots.Add(slot);
            }

            for (int i = 0; i < slots.Count; i++)
            {
                bool visible = i < capacity;
                slots[i].gameObject.SetActive(visible);
                if (!visible) continue;

                RectTransform slotRect = slots[i].rectTransform;
                slotRect.anchorMin = new Vector2((i + 0.08f) / capacity, 0f);
                slotRect.anchorMax = new Vector2((i + 0.92f) / capacity, 1f);
                slotRect.offsetMin = Vector2.zero;
                slotRect.offsetMax = Vector2.zero;
            }
        }

        for (int i = 0; i < capacity; i++)
        {
            slots[i].color = i < remaining ? availableColor : spentColor;
        }

        checkpointIcon.color = capacity > 0 ? availableColor : spentColor;
        statusLabel.text = capacity == 0 ? "0" : $"{remaining}/{capacity}";
        displayedCapacity = capacity;
        displayedRemaining = remaining;
    }
}
