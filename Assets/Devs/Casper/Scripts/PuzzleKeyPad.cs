using UnityEngine;
using UnityEngine.UI;

public class KeyPad : MonoBehaviour
{

    public Image[] symbolSprites;


    public int correctIndex = 0;


    public Image flickerImage;

    void Start()
    {
        if (flickerImage != null && correctIndex < symbolSprites.Length)
            flickerImage = symbolSprites[correctIndex];
    }
}