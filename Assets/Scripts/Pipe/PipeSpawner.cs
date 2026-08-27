using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private Transform prefab;
    [SerializeField] private float maxTimeToSpawn = 3f;
    [SerializeField] private float xAxisSpawnPos = 11f;
    [SerializeField] private float minYAxisSpawnPos = -2.2f;
    [SerializeField] private float maxYAxisSpawnPos = 2.2f;

    private void Start()
    {
        InvokeRepeating(nameof(this.Spawn), maxTimeToSpawn, maxTimeToSpawn);
    }

    private void Spawn()
    {
        Transform newObj = Instantiate(prefab);
        newObj.SetPositionAndRotation(new Vector3(xAxisSpawnPos, Random.Range(minYAxisSpawnPos, maxYAxisSpawnPos), 0f) , Quaternion.identity);
        newObj.SetParent(transform);
    }
}
