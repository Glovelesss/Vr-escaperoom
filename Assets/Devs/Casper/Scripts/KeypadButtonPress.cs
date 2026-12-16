using UnityEngine;
using UnityEngine.UI;

public class KeypadButtonPress : MonoBehaviour
{
    public KeyPad keypad;
    public SymbolPuzzleManager manager;

    [Tooltip("The symbol Image that sits in front of this button")]
    public Image symbol;

    [Tooltip("Only objects with this tag can press the button")]
    public string pressTag = "Player";

    bool pressed;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(pressTag) || pressed) return;
        pressed = true;
        manager.Press(symbol.sprite);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(pressTag)) pressed = false;
    }
}