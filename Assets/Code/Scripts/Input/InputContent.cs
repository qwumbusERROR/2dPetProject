using UnityEngine;

public sealed class InputContent
{
    public readonly Vector2Value MoveValue;
    public readonly Vector2Value LookValue;
    public readonly Vector2Value MousePosition;

    public InputContent(Vector2Value move, Vector2Value look, Vector2Value mousePos)
    {
        MoveValue = move;
        LookValue = look;
        MousePosition = mousePos;
    }
}
