using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{

    public float numeroUno;
    public float numeroDos; 

    // Start is called before the first frame update
    void Start()
    {
        float suma = numeroUno + numeroDos;
        float resta = numeroUno - numeroDos;
        float multiplicacion = numeroUno * numeroDos;
        float division = numeroUno / numeroDos;

        Debug.Log("El resultado de la suma entre " + numeroUno + " y " + numeroDos + " es: " + suma);
        Debug.Log("El resultado de la resta entre " + numeroUno + " y " + numeroDos + " es: " + resta);
        Debug.Log("El resultado de la multiplicación entre " + numeroUno + " y " + numeroDos + " es: " + multiplicacion);
        Debug.Log("El resultado de la división entre " + numeroUno + " y " + numeroDos + " es: " + division);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
