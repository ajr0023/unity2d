using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class movimientoRotacionDisparo : MonoBehaviour
{
    public float fuerzaBala = 5f;
    public GameObject prefabBala;
    public GameObject puntoDisparo;
    public float velocidadDeMovimiento = 5f;
    public float sensibilidadRaton = 5f;
    void Start()
    {
        
    }

    void Update()
    {
        float tecladoEnX = Input.GetAxis("Horizontal");
        float tecladoEnY = Input.GetAxis("Vertical");

        transform.Translate(x: tecladoEnX * velocidadDeMovimiento * Time.deltaTime, y: 0, z: tecladoEnY * velocidadDeMovimiento * Time.deltaTime);

        
        float movimientoX = Input.GetAxis("Mouse X");

        transform.Rotate(0, movimientoX * sensibilidadRaton, 0);


        if (Input.GetMouseButtonDown(0))
        {
            GameObject bala = Instantiate(prefabBala,puntoDisparo.transform.position,puntoDisparo.transform.rotation);
            Rigidbody rbBala = bala.GetComponent<Rigidbody>();
            rbBala.AddForce(puntoDisparo.transform.forward * fuerzaBala, ForceMode.Impulse);
            Destroy(bala, 5f);
        }
    }
}
