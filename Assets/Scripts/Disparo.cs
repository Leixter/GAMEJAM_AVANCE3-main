using UnityEngine;

public class Disparo : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private float alcance = 50f;
    [SerializeField] private float cadencia = 0.2f;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private ParticleSystem efectoDisparo;
    [SerializeField] private LayerMask capasImpactables;

    private float tiempoUltimoDisparo;
    private Camera camaraPrincipal;

    private void Awake()
    {
        camaraPrincipal = Camera.main;
    }

    private void Update()
    {
        if (Input.GetMouseButton(0) && PuedoDisparar())
        {
            Disparar();
            tiempoUltimoDisparo = Time.time;
        }
    }

    private bool PuedoDisparar()
    {
        return Time.time >= tiempoUltimoDisparo + cadencia;
    }

    private void Disparar()
    {
        if (efectoDisparo != null)
            efectoDisparo.Play();

        Ray rayo = new Ray(puntoDisparo.position, puntoDisparo.forward);

        if (Physics.Raycast(rayo, out RaycastHit impacto, alcance, capasImpactables))
        {
            Debug.DrawLine(rayo.origin, impacto.point, Color.red, 2f);

            if (impacto.collider.CompareTag("Enemy"))
            {
                Debug.Log("¡Enemigo abatido!");
                GameManager.Instance.EnemigoDerrotado();
                Destroy(impacto.collider.gameObject);
            }
            else
            {
                Debug.Log($"Impacto en: {impacto.collider.gameObject.name}");
            }
        }
        else
        {
            Debug.DrawRay(rayo.origin, rayo.direction * alcance, Color.yellow, 2f);
        }
    }
}