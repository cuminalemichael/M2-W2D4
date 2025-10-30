using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ES4 : MonoBehaviour
{
    [SerializeField] private int startNumber;
    [SerializeField] private int amount;
    // Start is called before the first frame update
    void Start()
    {
        while(amount >= 0)
        {
            Debug.Log(startNumber++);
            amount--;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
