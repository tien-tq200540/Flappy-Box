using UnityEngine;

public class PipeDestroySelf : MonoBehaviour
{
    [SerializeField] private float maxTimeToDestroySelf = 10f;

    private void Start()
    {
        Invoke(nameof(DestroySelf), maxTimeToDestroySelf);
    }

    private void DestroySelf()
    {
        Destroy(transform.parent.gameObject);
    }
}
