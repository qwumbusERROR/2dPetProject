using UnityEngine;

public sealed class PlayerMover 
{
    private readonly PlayerContent _playerContent;
    private readonly InputContent _inputContent;

    private Rigidbody2D _body;

    private Vector2Value _moveInput;

    public PlayerMover(PlayerContent player, InputContent input)
    {
        _playerContent = player;
        _inputContent = input;
        
        _body = _playerContent.Rigidbody;
        _moveInput = input.MoveValue;
    }

    public void MovePlayer(float time)
    {
        _body.MovePosition(_body.position + _moveInput.Value * time);
    }
}
