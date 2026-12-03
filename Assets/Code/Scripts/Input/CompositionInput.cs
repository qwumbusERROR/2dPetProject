using UnityEngine;

public class CompositionInput : MonoBehaviour
{
    [SerializeField] private Vector2Value _moveInput;
    [SerializeField] private Vector2Value _lookInput;
    [SerializeField] private Vector2Value _mousePosition;

    private InputSystem_Actions _action;

    private InputActionReader _reader;
    private InputActionUIReader _readerUI;

    private InputContent _content;
    public InputContent Content => _content;

    private InputMoveService _moveService;
    private InputLookService _lookService;
    private MousePositionService _mousePositionService;

    private void Awake()
    {
        _action = new InputSystem_Actions();
        _content = new InputContent(_moveInput, _lookInput, _mousePosition);

        _reader = new InputActionReader(_action);
        _readerUI = new InputActionUIReader(_action);

        _moveService = new InputMoveService(_moveInput, _reader);
        _lookService = new InputLookService(_lookInput, _reader);
        _mousePositionService = new MousePositionService(_mousePosition, _readerUI);
    }

    private void OnEnable()
    {
        _reader.Enable();
        _readerUI.Enable();

        _moveService.Subscribe();
        _lookService.Subscribe();
        _mousePositionService.Subscribe();
    }

    private void OnDisable()
    {
        _readerUI.Disable();
        _reader.Disable();

        _readerUI.Disposed();
        _reader.Disposed();

        _moveService.Disposed();
        _lookService.Disposed();
        _mousePositionService.Disposed();
    }
}
