using UnityEngine;
using UnityEngine.UI;

public class SymbolPuzzleManager : MonoBehaviour
{
    [Tooltip("The flickering Image under Symbolflasher")]
    public Image flickerImage;

    bool solved;

    public void Press(Sprite pressedSymbol)
    {
        if (solved) return;

        if (pressedSymbol == flickerImage.sprite)
        {
            solved = true;
            Debug.Log("Puzzle completed!");
        }
        else
        {
            Debug.Log("Wrong symbol");
        }
    }
}