using UnityEngine;

public class RobotLuxMover : MonoBehaviour
{
    public float speed = 2f;

    private float tiempo = 0f;

    void Update()
    {
        tiempo += Time.deltaTime * speed;

        // Hace que el tiempo vaya de 0 a 40 y vuelva a empezar
        float x = Mathf.Repeat(tiempo, 40f);

        float y = 13f * Mathf.Cos((x - 3f) * 0.18f) + 13f;

        transform.position = new Vector3(x, y, 0);
    }
}