using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShootController : MonoBehaviour
{
    public GameObject Bullet;
    public float shootForce;
    public Transform shootPoint;
    
    private GameObject bullet;

    public void Disparo()
    {
        // Instanciar bala
        bullet = Instantiate(Bullet, shootPoint.position, shootPoint.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(shootPoint.forward * shootForce, ForceMode.Impulse);
        Destroy(bullet, 3f);

        // Raycast
        RaycastHit hit;
        if (Physics.Raycast(shootPoint.position, shootPoint.forward, out hit, 100f))
        {
            Debug.Log(hit.collider.name);
        }

        // Sonido bala
        SoundController.Instance.ShootSound();

        // Vibrar
        StartCoroutine(VibrateForSeconds(0.5f, 1f, 0.3f, OVRInput.Controller.RTouch));

        
    }

    IEnumerator VibrateForSeconds(float duration, float frequency, float amplitude, OVRInput.Controller controller)
    {
        OVRInput.SetControllerVibration(frequency, amplitude, controller);
        yield return new WaitForSeconds(duration);
        OVRInput.SetControllerVibration(0, 0, controller);
    }

}


