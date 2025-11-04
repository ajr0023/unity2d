using UnityEngine;
using TMPro;

public class detectorEnemigo : MonoBehaviour
{
    public GameObject prefabDestruido;
    public float explosion;

    private ControladorJuego controlador;

    void Start()
    {
        controlador = FindObjectOfType<ControladorJuego>();
    }

    public void RecibirDisparo()
    {
        GameObject destruido = Instantiate(prefabDestruido, transform.position, transform.rotation);
        Rigidbody[] fragmentos = destruido.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody rb in fragmentos)
        {
            rb.AddExplosionForce(explosion, transform.position, 5f, 1f, ForceMode.Impulse);
        }

        Destroy(destruido, 5f);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("bala"))
        {
            RecibirDisparo();
            Destroy(other.gameObject);
            Destroy(gameObject);

            controlador.SumarEnemigoEliminado();
        }
    }
}