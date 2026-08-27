using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private void FixedUpdate()
    {
        transform.parent.Translate(Vector2.left * speed * Time.fixedDeltaTime);
    }
}
