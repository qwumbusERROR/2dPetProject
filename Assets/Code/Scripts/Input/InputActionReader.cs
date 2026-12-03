using UnityEngine;
using System;
using UnityEngine.InputSystem;

public sealed class InputActionReader : InputSystem_Actions.IPlayerActions
{
    private readonly InputSystem_Actions _actions;

    public event Action<Vector2> MoveEvent;
    public event Action<Vector2> LookEvent;

    public InputActionReader(InputSystem_Actions actions)
    {
        if(_actions != null) return;
        _actions = actions;

        _actions.Player.AddCallbacks(this);
    }

    public void Enable()
    {
        _actions.Player.Enable();
    }

    public void Disable()
    {
        _actions.Player.Disable();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnInteract(InputAction.CallbackContext context) { }
    public void OnLook(InputAction.CallbackContext context)     
    {
        LookEvent?.Invoke(context.ReadValue<Vector2>());
    }

    public void OnAttack(InputAction.CallbackContext context)   { }
    public void OnCrouch(InputAction.CallbackContext context)   { }
    public void OnJump(InputAction.CallbackContext context)     { }
    public void OnNext(InputAction.CallbackContext context)     { }
    public void OnPrevious(InputAction.CallbackContext context) { }
    public void OnSprint(InputAction.CallbackContext context)   { }

    public void Disposed()
    {
        _actions.Player.RemoveCallbacks(this);
    }
}
