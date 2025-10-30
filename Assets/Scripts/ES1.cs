using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class ES1 : MonoBehaviour
{
    [SerializeField] private int index;
    [SerializeField] private int num;

    // Start is called before the first frame update
    void Start()
    {
        while (index > 0)
        {
            Debug.Log(++num);
            --index;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
