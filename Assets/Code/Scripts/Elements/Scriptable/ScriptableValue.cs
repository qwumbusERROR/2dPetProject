using UnityEngine;

public abstract class ScriptableValue<T> : ScriptableObject
{
    private T _value;

    public T Value
    {
        get => _value;
        set => _value = value;
    }
}
