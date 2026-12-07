using UnityEngine;

public class VehicleMover : MonoBehaviour
{
    [HideInInspector] public float speed = 5f;
    private float boundX = 14f;

    void Update()
    {
        // Avance droit devant selon son orientation (gauche ou droite)
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // Se détruit une fois sorti de l'écran
        if (Mathf.Abs(transform.position.x) > boundX)
        {
            Destroy(gameObject);
        }
    }
}