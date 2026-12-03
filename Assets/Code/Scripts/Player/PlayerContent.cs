using UnityEngine;

public sealed class PlayerContent 
{
    public readonly Rigidbody2D Rigidbody;
    public readonly SpriteRenderer Sprite;

    public PlayerContent(Rigidbody2D rigidbody, SpriteRenderer sprite)
    {
        Rigidbody = rigidbody;
        Sprite = sprite;
    }

    public Vector2 GetPlayerPosition()
    {
        return Camera.main.WorldToScreenPoint(Rigidbody.transform.position);
    }
}
