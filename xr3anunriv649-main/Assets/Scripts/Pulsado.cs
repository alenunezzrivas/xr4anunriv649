using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;

public class MensajeTemporal : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;
    private Coroutine coroutine;
    public void OnClick(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        string mano = DetectHand(context);
        Mostrar($"{mano} - {context.control.name}", 2f);
    }
    private string DetectHand(InputAction.CallbackContext ctx)
    {
        XRController controller = (XRController)ctx.control.device;

        if (controller == XRController.leftHand)
            return "LEFT";

        if (controller == XRController.rightHand)
            return "RIGHT";

        return "UNKNOWN";
    }
    public void Mostrar(string mensaje, float duracion)
    {
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
        }

        coroutine = StartCoroutine(MostrarYBorrar(mensaje, duracion));
    }

    private IEnumerator MostrarYBorrar(string mensaje, float duracion)
    {
        texto.text = mensaje;
        texto.gameObject.SetActive(true);

        yield return new WaitForSeconds(duracion);

        texto.text = "";
        texto.gameObject.SetActive(false);

        coroutine = null;
    }
}


