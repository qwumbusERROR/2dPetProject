using UnityEngine;

public sealed class InputMoveService
{
    private readonly Vector2Value _input;
    private readonly InputActionReader _reader;

    public InputMoveService(Vector2Value input, InputActionReader reader)
    {
        _input = input;
        _reader = reader;
    }

    public void Subscribe()
    {
        _reader.MoveEvent += Take;
    }

    public void Disposed()
    {
        _reader.MoveEvent -= Take;
    }

    private void Take(Vector2 value)
    {
        _input.Value = value;
    }
}
