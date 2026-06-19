using UnityEngine;

public class MonedaDiagonal : MonoBehaviour
{
    public Vector2 puntoA = new Vector2(-5f, -1.5f);
    public Vector2 puntoB = new Vector2(5f, 3.5f);

    public float velocidad = 2f;

    private Vector2 destino;

    void Start()
    {
        transform.position = puntoA;
        destino = puntoB;
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(
            transform.position,
            destino,
            velocidad * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, destino) < 0.05f)
        {
            destino = (destino == puntoB) ? puntoA : puntoB;
        }
    }
}