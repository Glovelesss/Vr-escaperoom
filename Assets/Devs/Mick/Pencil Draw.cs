using UnityEngine;

/// <summary>
/// Put this on the pencil. When the tip comes close to the canvas plane,
/// it paints onto a runtime texture and leaves a permanent trace.
/// No Render Texture or Draw Camera needed.
/// </summary>
public class PencilDraw : MonoBehaviour
{
    [Header("Canvas")]
    public Renderer canvasRenderer;     // Draw Plane's Mesh Renderer
    public Collider canvasCollider;     // Draw Plane's collider (Mesh Collider)
    public int textureSize = 1024;
    public Color canvasColor = Color.white;

    [Header("Pencil")]
    public Transform tip;               // empty child at the pencil tip (optional)
    public Color drawColor = Color.red;
    public int brushRadius = 4;         // in pixels
    public float touchDistance = 0.03f; // how close (world units) counts as touching

    Texture2D tex;
    Vector2Int lastPixel;
    bool hasLast;
    bool dirty;

    void Start()
    {
        tex = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        ClearCanvas();

        // Works with URP (_BaseMap) and the built-in pipeline (_MainTex)
        Material m = canvasRenderer.material;
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", tex);
        if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", tex);
    }

    void Update()
    {
        Transform t = tip != null ? tip : transform;
        Vector3 up = canvasCollider.transform.up;

        // Short ray straight at the canvas surface, centred on the tip
        Ray ray = new Ray(t.position + up * touchDistance, -up);

        if (canvasCollider.Raycast(ray, out RaycastHit hit, touchDistance * 2f))
        {
            Vector2 uv = hit.textureCoord;
            Vector2Int p = new Vector2Int((int)(uv.x * textureSize), (int)(uv.y * textureSize));

            if (hasLast) DrawLine(lastPixel, p);
            else Stamp(p);

            lastPixel = p;
            hasLast = true;
            dirty = true;
        }
        else
        {
            hasLast = false; // lifted the pencil, so don't connect to the next stroke
        }

        if (dirty)
        {
            tex.Apply();
            dirty = false;
        }
    }

    void DrawLine(Vector2Int a, Vector2Int b)
    {
        int steps = Mathf.Max(Mathf.Abs(b.x - a.x), Mathf.Abs(b.y - a.y));
        if (steps == 0) { Stamp(b); return; }

        for (int i = 0; i <= steps; i++)
        {
            float f = i / (float)steps;
            Stamp(new Vector2Int(
                Mathf.RoundToInt(Mathf.Lerp(a.x, b.x, f)),
                Mathf.RoundToInt(Mathf.Lerp(a.y, b.y, f))));
        }
    }

    void Stamp(Vector2Int c)
    {
        int r = brushRadius;
        for (int y = -r; y <= r; y++)
        {
            for (int x = -r; x <= r; x++)
            {
                if (x * x + y * y > r * r) continue;
                int px = c.x + x, py = c.y + y;
                if (px < 0 || py < 0 || px >= textureSize || py >= textureSize) continue;
                tex.SetPixel(px, py, drawColor);
            }
        }
    }

    public void ClearCanvas()
    {
        Color[] fill = new Color[textureSize * textureSize];
        for (int i = 0; i < fill.Length; i++) fill[i] = canvasColor;
        tex.SetPixels(fill);
        tex.Apply();
    }
}