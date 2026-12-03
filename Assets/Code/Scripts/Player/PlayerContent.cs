using UnityEngine;

public sealed class PlayerContent 
{
    public readonly Rigidbody2D Rigidbody;

    public PlayerContent(Rigidbody2D rigidbody)
    {
        Rigidbody = rigidbody;
    }
}
