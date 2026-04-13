using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleDirectionalLight : MonoBehaviour
{
    public Light directionalLight;

    public void Cambiar(InputAction.CallbackContext ctx)
    {
        if (ctx.phase == InputActionPhase.Performed)
        {
            directionalLight.enabled = !directionalLight.enabled;
            Debug.Log("Directional Light: " + 
                      (directionalLight.enabled ? "ENCENDIDA" : "APAGADA"));
        }
    }
}

