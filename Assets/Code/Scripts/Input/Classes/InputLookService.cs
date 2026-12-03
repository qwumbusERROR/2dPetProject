using UnityEngine;

public sealed class InputLookService
{
    private readonly Vector2Value _input;
    private readonly InputActionReader _reader;

    public InputLookService(Vector2Value input, InputActionReader reader)
    {
        _input = input;
        _reader = reader;
    }

    public void Subscribe()
    {
        _reader.LookEvent += Take;
    }

    public void Disposed()
    {
        _reader.LookEvent -= Take;
    }

    private void Take(Vector2 value)
    {
        _input.Value = value;
    }
}
