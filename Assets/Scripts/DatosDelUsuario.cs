using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{
    public string nombre = "Julián";
    public int edad = 16;
    public float estatura = 1.65f;
    public bool esDonante = true;

    void Start()
    {
        string mensajeDonante;

        if (esDonante)
        {
            mensajeDonante = "y soy donante de órganos";
        }
        else
        {
            mensajeDonante = "y no soy donante de órganos";
        }

        Debug.Log("Mi nombre es " + nombre + ", tengo " + edad + " y mido " + estatura + " metros " + mensajeDonante);
    }

    void Update()
    {
        
    }
}