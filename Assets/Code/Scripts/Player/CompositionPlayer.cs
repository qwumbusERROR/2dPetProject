using UnityEngine;

public sealed class CompositionPlayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spritePlayer;
    private Rigidbody2D _rigidbody;

    private PlayerContent _content;
    public PlayerContent Content => _content;

    private PlayerMover _mover;
    private PlayerVisual _visual;

    private CompositionInput _compositionInput;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _content = new PlayerContent(_rigidbody, _spritePlayer);

        _compositionInput = FindFirstObjectByType<CompositionInput>();
        _mover = new PlayerMover(_content, _compositionInput.Content);
        _visual = new PlayerVisual(_content, _compositionInput.Content);
    }

    private void FixedUpdate()
    {
        _mover.MovePlayer(Time.fixedDeltaTime);
    }

    private void Update()
    {
        _visual.FacingDirection();
    }
}
