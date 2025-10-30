using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ES5 : MonoBehaviour
{
    [SerializeField] private int numberToFind;
    [SerializeField] private int arraySize;
    [SerializeField] private int numberOffset;

    // Start is called before the first frame update
    void Start()
    {
        int[] numbers = new int[arraySize];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = Random.Range(numberToFind - numberOffset, numberToFind + numberOffset); 
            if (numbers[i] == numberToFind)
            {
                Debug.Log($"{numbers[i]} Found");
            }
            else 
            {
                Debug.Log($"{numbers[i]} Not Found");
            }
        }
        Debug.Log("Iterations Finished");
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
