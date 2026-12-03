using UnityEngine;

public sealed class PlayerVisual
{
    private readonly PlayerContent _playerContent;
    private readonly InputContent _input;

    public PlayerVisual(PlayerContent player, InputContent input)
    {
        _playerContent = player;
        _input = input;
    }

    public void FacingDirection()
    {
        var mousePosition = _input.MousePosition.Value;
        var playerPos = _playerContent.GetPlayerPosition();

        if(mousePosition.x < playerPos.x)
        {
            _playerContent.Sprite.flipX = true;
        }
        else
        {
            _playerContent.Sprite.flipX = false;
        }
    }
}
