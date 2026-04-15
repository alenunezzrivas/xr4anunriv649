using UnityEngine;

public class CanSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] canPrefabs;
    private Can currentCan;
    private bool isRespawning = false;

    private void Start()
    {
        SpawnNewCan();
    }

    private void SpawnNewCan()
    {
        isRespawning = false;

        GameObject prefab = canPrefabs[Random.Range(0, canPrefabs.Length)];
        GameObject newCan = Instantiate(prefab, transform.position, Quaternion.identity);

        currentCan = newCan.GetComponent<Can>();
        currentCan.SetSpawner(this);
    }

    public void RespawnCan(Can oldCan)
    {
        if (isRespawning) return; // ← evita múltiples respawns simultáneos
        isRespawning = true;

        Destroy(oldCan.gameObject);

        // spawn de la nueva lata
        SpawnNewCan();
    }
}