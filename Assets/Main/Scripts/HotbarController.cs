using UnityEngine;
using UnityEngine.InputSystem;
using System;


public class HotbarController : MonoBehaviour
{
    [Header("Hotbar Settings")]
    [SerializeField] private int slotCount = 4;

    [SerializeField] private InputActionReference selectSlot1;
    [SerializeField] private InputActionReference selectSlot2;
    [SerializeField] private InputActionReference selectSlot3;
    [SerializeField] private InputActionReference selectSlot4;

    [SerializeField] private InputActionReference scrollHotbar;
    [SerializeField] private InputActionReference nextSlot;
    [SerializeField] private InputActionReference previousSlot;

    public int SelectedSlot { get; private set; } = 0;

    public event Action<int> OnSlotChanged;

    private void OnEnable()
    {
        selectSlot1.action.performed += Slot1;
        selectSlot2.action.performed += Slot2;
        selectSlot3.action.performed += Slot3;
        selectSlot4.action.performed += Slot4;

        scrollHotbar.action.performed += Scroll;
        nextSlot.action.performed += Next;
        previousSlot.action.performed += Previous;

        selectSlot1.action.Enable();
        selectSlot2.action.Enable();
        selectSlot3.action.Enable();
        selectSlot4.action.Enable();
        scrollHotbar.action.Enable();
        nextSlot.action.Enable();
        previousSlot.action.Enable();
    }

    private void OnDisable()
    {
        selectSlot1.action.performed -= Slot1;
        selectSlot2.action.performed -= Slot2;
        selectSlot3.action.performed -= Slot3;
        selectSlot4.action.performed -= Slot4;

        scrollHotbar.action.performed -= Scroll;
        nextSlot.action.performed -= Next;
        previousSlot.action.performed -= Previous;

        selectSlot1.action.Disable();
        selectSlot2.action.Disable();
        selectSlot3.action.Disable();
        selectSlot4.action.Disable();
        scrollHotbar.action.Disable();
        nextSlot.action.Disable();
        previousSlot.action.Disable();
    }

    private void Slot1(InputAction.CallbackContext ctx) => SelectSlot(0);
    private void Slot2(InputAction.CallbackContext ctx) => SelectSlot(1);
    private void Slot3(InputAction.CallbackContext ctx) => SelectSlot(2);
    private void Slot4(InputAction.CallbackContext ctx) => SelectSlot(3);

    private void Next(InputAction.CallbackContext ctx)
    {
        GoToNextSlot();
    }

    private void Previous(InputAction.CallbackContext ctx)
    {
        GoToPreviousSlot();
    }

    private void GoToNextSlot()
    {
        SelectSlot((SelectedSlot + 1) % slotCount);
    }

    private void GoToPreviousSlot()
    {
        SelectSlot((SelectedSlot - 1 + slotCount) % slotCount);
    }

    private void Scroll(InputAction.CallbackContext ctx)
    {
        float scrollValue = ctx.ReadValue<Vector2>().y;

        if (scrollValue > 0)
            GoToNextSlot();
        else if (scrollValue < 0)
            GoToPreviousSlot();
    }

    public void SelectSlot(int slot)
    {
        if (slot < 0 || slot >= slotCount)
            return;

        if (SelectedSlot == slot)
            return;

        SelectedSlot = slot;

        Debug.Log("Selected Hotbar Slot: " + (SelectedSlot + 1));

        OnSlotChanged?.Invoke(SelectedSlot);
    }
}
