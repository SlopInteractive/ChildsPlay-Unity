using UnityEngine;

public abstract class IHandledInput  : MonoBehaviour
{
    public abstract void Move(Vector2 direction);
    public abstract void Interact();
    public abstract void Dash();
}
