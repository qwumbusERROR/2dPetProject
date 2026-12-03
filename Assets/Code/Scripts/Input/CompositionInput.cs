using UnityEngine;

public class CompositionInput : MonoBehaviour
{
    [SerializeField] private Vector2Value _moveInput;

    private InputSystem_Actions _action;
    private InputActionReader _reader;
    private InputContent _content;
    public InputContent Content => _content;

    private InputMoveService _moveService;

    private void Awake()
    {
        _action = new InputSystem_Actions();
        _content = new InputContent(_moveInput);

        _reader = new InputActionReader(_action);
        _moveService = new InputMoveService(_moveInput, _reader);
    }

    private void OnEnable()
    {
        _action.Enable();
        _moveService.Subscribe();
    }

    private void OnDisable()
    {
        _action.Disable();

        _reader.Disposed();
        _moveService.Disposed();
    }
}
