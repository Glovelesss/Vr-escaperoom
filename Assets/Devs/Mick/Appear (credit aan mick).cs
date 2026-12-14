using UnityEngine;

public class Appear : MonoBehaviour
{
    //---DissolveVars---//
    [SerializeField] private float dissolveDuration = 2f;
    [SerializeField] private bool startDissolved = true;

    private static readonly int DissolveId = Shader.PropertyToID("_DissolveStrength");

    private Material dissolveMaterial;
    private float strength;          
    private bool litThisFrame;
    public bool IsRevealed => strength <= 0.01f;  

    //---Unity Methods---//
    private void Awake()
    {
        dissolveMaterial = GetComponent<Renderer>().material;
        strength = startDissolved ? 1f : 0f;
        dissolveMaterial.SetFloat(DissolveId, strength);
    }

    private void OnDestroy()
    {
        if (dissolveMaterial != null) Destroy(dissolveMaterial);
    }

    public void Illuminate() => litThisFrame = true;

    private void LateUpdate()
    {
        float target = litThisFrame ? 0f : 1f;

        if (!Mathf.Approximately(strength, target))
        {
            strength = Mathf.MoveTowards(strength, target, Time.deltaTime / Mathf.Max(0.01f, dissolveDuration));
            dissolveMaterial.SetFloat(DissolveId, strength);
        }

        litThisFrame = false;
    }
}