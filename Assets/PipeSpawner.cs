using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject PipePreFab;
    public float SpawnRate = 3f;
    public float HeightOffset = 1;
        public UIManager uiManager;

    void Start()
    {
        InvokeRepeating("spawnPipe", 0f, SpawnRate);
    }

    void spawnPipe()
{
    float yPosition = transform.position.y + Random.Range(-HeightOffset, HeightOffset);
    Instantiate(PipePreFab, new Vector3(transform.position.x, yPosition, 0), Quaternion.identity);
}
}
