using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorJuego : MonoBehaviour
{
    public TextMeshProUGUI mensajePantalla;
    public TextMeshProUGUI siguienteNivel;
    public int enemigosEliminados = 0;

    void Start()
    {
        //siguienteNivel.gameObject.SetActive(false);
    }

    public void SumarEnemigoEliminado()
    {
        Debug.Log("sumar 1");
        enemigosEliminados++;
        mensajePantalla.text = "Puntuacion: " + enemigosEliminados;
    }

    void Update()
    {
        if (enemigosEliminados == 4)
        {
            siguienteNivel.gameObject.SetActive(true);
        }

        if (enemigosEliminados == 4 && Input.GetKeyDown(KeyCode.P))
        {
            SceneManager.LoadScene("Nivel2");
        }
    }
}
