using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Asegura que este componente siempre tenga un LineRenderer adjunto
[RequireComponent(typeof(LineRenderer))]
public class FuncionCuadratica : MonoBehaviour
{
    // ----- CONFIGURACIÓN DESDE EL INSPECTOR -----

    [Header("Coeficientes de la función")]
    // Coeficiente cuadrático (a) de la parábola y = ax² + bx + c
    public float a = 1f;
    // Coeficiente lineal (b)
    public float b = 0f;
    // Término constante (c)
    public float c = 0f;

    [Header("Rango de X")]
    // Límite inferior del eje X
    public float xMin = -10f;
    // Límite superior del eje X
    public float xMax = 10f;
    // Número de segmentos/puntos que compondrán la línea (más puntos = curva más suave)
    public int resolution = 100;
    public float drawSpeed = 0.5f;

    // Referencia al componente LineRenderer
    private LineRenderer lineRenderer;

    // Método que se ejecuta al iniciar la escena
    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        StartCoroutine(AnimateQuadraticFunction());

    }

    // Dibuja la función cuadrática usando puntos en un LineRenderer
    void DibujarFuncionCudratica()
    {
        // Define cuántos puntos tendrá la línea
        lineRenderer.positionCount = resolution + 1;

        // Calcula la distancia entre cada punto del eje X
        float step = (xMax - xMin) / resolution;


        // Recorre todos los puntos para construir la curva
        for (int i = 0; i <= resolution; i++)
        {
            // Calcula el valor de X actual
            float x = xMin + step * i;

            // Calcula el valor de Y usando la fórmula cuadrática
            float y = a * x * x + b * x + c;

            // Asigna la posición del punto en el espacio
            lineRenderer.SetPosition(i, new Vector3(x, y, 0));
        }
    }
    IEnumerator AnimateQuadraticFunction()
{
    lineRenderer.positionCount = 0;

    float step = (xMax - xMin) / resolution;

    for (int i = 0; i <= resolution; i++)
    {
        float x = xMin + step * i;
        float y = a * x * x + b * x + c;

        lineRenderer.positionCount = i + 1;
        lineRenderer.SetPosition(i, new Vector3(x, y, 0));

        yield return new WaitForSeconds(drawSpeed);
    }
}
}
