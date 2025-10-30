using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ES3 : MonoBehaviour
{
    [SerializeField] private int a = 30;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < a; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Debug.Log($"{i} FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                Debug.Log($"{i} Fizz");
            }
            else if (i % 5 == 0)
            {
                Debug.Log($"{i} Buzz");
            }
            else
            {
                Debug.Log(i);
            }

        }

    }

    // Update is called once per frame
    void Update()
    {

    }
}
