using UnityEngine;

public sealed class InputContent
{
    public readonly Vector2Value MoveValue;

    public InputContent(Vector2Value move)
    {
        MoveValue = move;
    }
}
