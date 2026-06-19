using UnityEngine;

public class PlataformaParabola : MonoBehaviour
{
    public float velocidad = 2f;

    private float x = -4f;

    void Update()
    {
        x += velocidad * Time.deltaTime;

        if (x > 4f)
        {
            x = -4f;
        }

        float y = -0.1f * x * x + 2f;

        transform.position = new Vector3(x, y, 0);
    }
}