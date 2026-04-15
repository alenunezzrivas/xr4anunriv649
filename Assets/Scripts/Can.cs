using UnityEngine;

public class Can : MonoBehaviour
{
    public int points = 10;

    private bool hasBeenHit = false;
    private Collider col;
    private CanSpawner spawner;
    private int originalLayer;

    private void Awake()
    {
        col = GetComponent<Collider>();
        originalLayer = gameObject.layer;
    }

    public void SetSpawner(CanSpawner spawner)
    {
        this.spawner = spawner;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (hasBeenHit) return;

        if (other.collider.CompareTag("Bullet"))
        {
            hasBeenHit = true;

            GameManager.Instance.AddScore(points);

            // Quitar solo el collider de impacto
            col.enabled = false;

            // Mover la lata a un layer sin colisiones
            gameObject.layer = LayerMask.NameToLayer("IgnoreCanHit");

            // Destruir la bala (opcional)
            Destroy(other.gameObject);

            StartCoroutine(RespawnAfterSeconds(1.5f));
        }
    }

    private System.Collections.IEnumerator RespawnAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        // Restaurar layer por si reaparece igual
        gameObject.layer = originalLayer;

        spawner.RespawnCan(this);
    }
}