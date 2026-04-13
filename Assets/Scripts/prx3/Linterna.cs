using UnityEngine;

public class Linterna : MonoBehaviour
{
    public Light touchLight;

    private void Start()
    {
        touchLight.enabled = false; // empieza encendida (opcional)
    }

    public void CambiarLight()
    {
        touchLight.enabled = !touchLight.enabled;
        Debug.Log("Linterna: " + 
                  (touchLight.enabled ? "ENCENDIDA" : "APAGADA"));
    }
}