using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class DeclaracionDeVariables : MonoBehaviour
{
    public int Variable1 = 6;
    public float Variable2 = 7;
    public string Variable3 = "hola mundo";
    public bool Variable4 = (true);

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(Variable1);
        Debug.Log(Variable2);
        Debug.Log(Variable3);
        Debug.Log(Variable4);


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
