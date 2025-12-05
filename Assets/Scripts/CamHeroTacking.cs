using UnityEngine;

public class CamHeroTacking : MonoBehaviour
{
    public Transform target;     // O personagem a ser seguido
    public float smoothSpeed = 0.125f; // Suavidade do movimento da câmera

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
 
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // trava o eixo Z
        smoothedPosition.z = transform.position.z;

        transform.position = smoothedPosition;
    }
}
