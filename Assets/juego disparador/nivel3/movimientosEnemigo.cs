using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movimientosEnemigo : MonoBehaviour
{
    public float velocidad = 1f;
    public float rangoSuelo = 3f;
    private Vector3 destino;

    void Start()
    {
        ElegirNuevoDestino();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(current: transform.position, target: destino, maxDistanceDelta: velocidad * Time.deltaTime);

        if (transform.position == destino)
        {
            ElegirNuevoDestino();
        }
    }
    void ElegirNuevoDestino()
    {
        float rangoAleatorioX = Random.Range(-50, 50);
        float rangoAleatorioZ = Random.Range(-50, 50);

        destino = new Vector3(rangoAleatorioX, transform.position.y, rangoAleatorioZ);
    }
}
