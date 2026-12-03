using UnityEngine;
using System;
using UnityEngine.InputSystem;

public sealed class InputActionUIReader : InputSystem_Actions.IUIActions
{
    private readonly InputSystem_Actions _actions;

    public event Action<Vector2> PointEvent;

    public event Action ClickEvent;
    public event Action RightClickEvent;
    public event Action MiddleClickEvent;
    public event Action<Vector2> ScrollWheelEvent;

    public InputActionUIReader(InputSystem_Actions actions)
    {
        if (_actions != null) return;
        _actions = actions;

        _actions.UI.AddCallbacks(this);
    }

    public void Enable()
    {
        _actions.UI.Enable();
    }

    public void Disable()
    {
        _actions.UI.Disable();
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        PointEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnClick(InputAction.CallbackContext context)
    {
        if (context.performed) ClickEvent?.Invoke();
    }

    public void OnRightClick(InputAction.CallbackContext context)
    {
        if (context.performed) RightClickEvent?.Invoke();
    }

    public void OnMiddleClick(InputAction.CallbackContext context)
    {
        if (context.performed) MiddleClickEvent?.Invoke();
    }

    public void OnScrollWheel(InputAction.CallbackContext context)
    {
        ScrollWheelEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnNavigate(InputAction.CallbackContext context) { }
    public void OnSubmit(InputAction.CallbackContext context)   { }
    public void OnCancel(InputAction.CallbackContext context)   { }
    public void OnTrackedDevicePosition(InputAction.CallbackContext context) { }
    public void OnTrackedDeviceOrientation(InputAction.CallbackContext context) { }

    public void Disposed()
    {
        _actions.UI.RemoveCallbacks(this);
    }
}