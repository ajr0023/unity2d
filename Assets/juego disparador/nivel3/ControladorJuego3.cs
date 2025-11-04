using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorJuego3 : MonoBehaviour
{
    public TextMeshProUGUI mensajePantalla;
    public TextMeshProUGUI hasGanado;
    public int enemigosEliminados = 0;

    void Start()
    {
        hasGanado.gameObject.SetActive(false);
    }

    public void SumarEnemigoEliminado()
    {
        Debug.Log("sumar 1");
        enemigosEliminados++;
        mensajePantalla.text = "Puntuacion: " + enemigosEliminados;
    }

    void Update()
    {
        if (enemigosEliminados == 2)
        {
            hasGanado.gameObject.SetActive(true);
        }
    }
}
