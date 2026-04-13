using UnityEngine;

public class ShootController : MonoBehaviour
{
    public GameObject Bullet;
    public float shootForce;
    public Transform shootPoint;
    private GameObject bullet;

    public void Disparo()
    {
        bullet = Instantiate(Bullet, shootPoint.position, shootPoint.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce, ForceMode.Force);
        Destroy(bullet, 3f);
    }
}