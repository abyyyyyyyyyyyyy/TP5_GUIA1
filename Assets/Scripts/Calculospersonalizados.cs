using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Calculospersonalizados : MonoBehaviour
{
    public float num1;
    public float num2;
    public float resultadoS;
    public float resultadoR;
    public float resultadoD;
    public float resultadoM;

    // Start is called before the first frame update
    void Start()
    {
       resultadoS = num1 + num2;
       resultadoR = num1 - num2;
       resultadoM = num1 * num2;
       resultadoD = num1 / num2;

       Debug.Log("El resultado de la suma entre " + num1 + " y " + num2 + " es " + resultadoS);
       Debug.Log("El resultado de la resta entre " + num1 + " y " + num2 + " es " + resultadoR);
       Debug.Log("El resultado de la multiplicacion entre " + num1 + " y " + num2 + " es " + resultadoM);
       Debug.Log("El resultado de la division entre " + num1 + " y " + num2 + " es " + resultadoD);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
