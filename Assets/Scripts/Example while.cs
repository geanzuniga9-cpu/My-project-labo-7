using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Examplewhile : MonoBehaviour
{
    public int Count = 10;
    public bool IsValid = false;
    public List<string> nombres = new List<string>() { "A", "B", "C", "D", "E" };
    int[] numeros = new int[] { 1, 2, 3, 4, 5 };
    void Start()
    {
        //Debug.Log(nombres[nombres.Count-]);
        int i = 0;

        while(i < nombres.Count)
        {
            Debug.Log("El elemento es l posicion: " + i + " y el valor es: " + nombres[i]);

            i++;
        }
        while (i < nombres.Count)
        {
            Debug.Log(nombres[i]);
            if(nombres[i] == "C")
            {
                Debug.Log("El elemento C se encuentra en la posicion " + i);     
            }

            i++;
        }

        while (Count > 0)
        {
            Debug.Log("Cuenta regresiva: " + Count);
            //Count--;
        }
        while(!IsValid)
        {
            Debug.Log("Se a logrado verificar al jugador");
            //IsValid = true;
        }
    }

    
    void Update()
    {
        
    }
}
