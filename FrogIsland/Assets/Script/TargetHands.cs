using UnityEngine;

public class TargetHands : MonoBehaviour
{
    [SerializeField] private Transform camara;
    [SerializeField] private float distanciaMaxima = 3f;
    [SerializeField] private float radio = 0.3f;
    [SerializeField] private LayerMask obstaculos;

    void LateUpdate()
    {
        float distancia = distanciaMaxima;

        if (Physics.SphereCast(camara.position, radio, camara.forward, out RaycastHit hit,
                distanciaMaxima, obstaculos, QueryTriggerInteraction.Ignore))
        {
            distancia = hit.distance;
        }

        transform.position = camara.position + camara.forward * distancia;
    }
}
