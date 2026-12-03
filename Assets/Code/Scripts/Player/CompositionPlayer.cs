using UnityEngine;

public sealed class CompositionPlayer : MonoBehaviour
{
    private Rigidbody2D _rigidbody;

    private PlayerContent _content;
    public PlayerContent Content => _content;

    private PlayerMover _mover;
    private CompositionInput _compositionInput;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _content = new PlayerContent(_rigidbody);

        _compositionInput = FindFirstObjectByType<CompositionInput>();
        _mover = new PlayerMover(_content, _compositionInput.Content);
    }

    private void FixedUpdate()
    {
        _mover.MovePlayer(Time.fixedDeltaTime);
    }
}
