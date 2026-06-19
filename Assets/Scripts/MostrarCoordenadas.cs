using UnityEngine;
using TMPro;

public class MostrarCoordenadas : MonoBehaviour
{
    public TextMeshProUGUI textoCoordenadas;

    void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        textoCoordenadas.text =
            "X: " + mousePos.x.ToString("F2") +
            "\nY: " + mousePos.y.ToString("F2");
    }
}