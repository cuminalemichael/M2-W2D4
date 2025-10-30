using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ES2 : MonoBehaviour
{
    [SerializeField] int[] array = new int[4];
    int somma;
    int moltiplicazione = 1;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < array.Length; i++)
        {
            somma += array[i];
            moltiplicazione *= array[i];
        }
        Debug.Log($"la somma di tutti i numeri è: {somma}");
        Debug.Log($"la moltiplicazione di tutti i numeri è: {moltiplicazione}");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
