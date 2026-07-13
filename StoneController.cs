using UnityEngine;

/// <summary>
/// Su sekme dalgası efekti. Ripple prefab'ına eklenir.
/// Büyüyüp solarak kaybolur.
/// </summary>
public class RippleEffect : MonoBehaviour
{
    public float expandSpeed = 3f;
    public float fadeSpeed = 2f;
    public float maxScale = 2f;

    private SpriteRenderer sr;
    private float timer;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        transform.localScale = Vector3.one * 0.1f;
        sr.color = new Color(1f, 1f, 1f, 0.7f);
    }

    void Update()
    {
        timer += Time.deltaTime;
        float s = Mathf.Lerp(0.1f, maxScale, timer * expandSpeed);
        transform.localScale = new Vector3(s, s * 0.3f, 1f);
        Color c = sr.color;
        c.a = Mathf.Lerp(0.7f, 0f, timer * fadeSpeed);
        sr.color = c;
        if (timer > 2f) Destroy(gameObject);
    }
}
