using UnityEngine;
using TMPro;

public class detectorEnemigo2 : MonoBehaviour
{
    public GameObject prefabDestruido;
    public float explosion;
    public float velocidadRotacion = 50f;
    private ControladorJuego2 controlador;

    void Start()
    {
        controlador = FindObjectOfType<ControladorJuego2>();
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
    void Update()
    {
        transform.Rotate(0, velocidadRotacion * Time.deltaTime, 0);
    }
}