using System.Collections;
using UnityEngine;

public class FlickerSymbol : MonoBehaviour
{
    public GameObject symbol;

    [Header("Timing")]
    public float interval = 4f;       
    public int flickerCount = 4;         
    public float flickerOnTime = 0.06f; 
    public float flickerOffTime = 0.05f; 
    public float finalHoldTime = 0.4f;   

    void Start()
    {
        if (symbol == null) symbol = gameObject;
        symbol.SetActive(false);
        StartCoroutine(FlickerLoop());
    }

    IEnumerator FlickerLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(interval);

            for (int i = 0; i < flickerCount; i++)
            {
                symbol.SetActive(true);
                yield return new WaitForSeconds(flickerOnTime);
                symbol.SetActive(false);
                yield return new WaitForSeconds(flickerOffTime);
            }

            // final appearance
            symbol.SetActive(true);
            yield return new WaitForSeconds(finalHoldTime);
            symbol.SetActive(false);
        }
    }
}