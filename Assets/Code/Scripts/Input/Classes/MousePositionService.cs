using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MousePositionService : MonoBehaviour
{
    private readonly Vector2Value _position;
    private readonly InputActionUIReader _reader;

    public MousePositionService(Vector2Value position, InputActionUIReader reader)
    {
        _position = position;
        _reader = reader;
    }

    public void Subscribe()
    {
        _reader.PointEvent += Take;
    }

    public void Disposed()
    {
        _reader.PointEvent -= Take;
    }

    private void Take(Vector2 value)
    {
        _position.Value = value;
    }
}