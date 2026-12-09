using UnityEngine;
using UnityEngine.UI;

public class HotbarUI : MonoBehaviour
{
    [Header("Hotbar Reference")]
    [SerializeField] private HotbarController hotbarController;

    [Header("Hotbar Slots")]
    [SerializeField] private Image[] slotImages;

    [Header("Slot Colours")]
    [SerializeField] private Color selectedColour;
    [SerializeField] private Color unselectedColour;

    private void OnEnable()
    {
        if (hotbarController != null)
        {
            hotbarController.OnSlotChanged += UpdateSelection;
        }
    }

    private void Start()
    {
        if (hotbarController != null)
        {
            UpdateSelection(hotbarController.SelectedSlot);
        }
    }

    private void OnDisable()
    {
        if (hotbarController != null)
        {
            hotbarController.OnSlotChanged -= UpdateSelection;
        }
    }

    private void UpdateSelection(int selectedSlot)
    {
        for (int i = 0; i < slotImages.Length; i++)
        {
            if (slotImages[i] == null)
                continue;

            if (i == selectedSlot)
            {
                slotImages[i].color = selectedColour;
            }
            else
            {
                slotImages[i].color = unselectedColour;
            }
        }
    }
}
