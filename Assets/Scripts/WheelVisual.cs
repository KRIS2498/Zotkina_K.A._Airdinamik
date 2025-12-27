using UnityEngine;

public class WheelVisual : MonoBehaviour
{
    [SerializeField] private Transform wheelMesh;
    [SerializeField] private float wheelRadius = 0.3f;

    private Vector3 initialPosition;
    private KartController kartController;

    private void Start()
    {
        initialPosition = wheelMesh.localPosition;
        kartController = GetComponentInParent<KartController>();
    }

    private void Update()
    {
        if (kartController == null) return;

        // Simple wheel bounce based on suspension
        RaycastHit hit;
        float maxDist = 0.5f + wheelRadius;

        if (Physics.Raycast(transform.position, -transform.up, out hit, maxDist))
        {
            float compression = 1f - (hit.distance - wheelRadius) / 0.5f;
            compression = Mathf.Clamp01(compression);

            Vector3 newPos = initialPosition;
            newPos.y -= compression * 0.3f;
            wheelMesh.localPosition = newPos;
        }
        else
        {
            wheelMesh.localPosition = initialPosition;
        }
    }
}