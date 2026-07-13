using UnityEngine;

/// <summary>
/// Taşın suda sekme, batma ve nilüfere çarpma davranışlarını yönetir.
/// Stone prefab'ına eklenir.
/// </summary>
public class StoneController : MonoBehaviour
{
    [Header("Sekme Ayarları")]
    public int maxSkips = 5;
    public float skipBounceForce = 8f;
    public float horizontalDecay = 0.7f;
    public float waterYLevel = 1.5f;
    public float minHorizontalSpeed = 0.5f;

    [Header("Efekt Prefabları")]
    public GameObject rippleEffect;
    public GameObject splashEffect;

    private int currentSkips;
    private bool isLaunched;
    private bool hasSunk;
    private Rigidbody2D rb;
    private GameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gameManager = FindObjectOfType<GameManager>();
    }

    public void OnLaunched()
    {
        isLaunched = true;
        currentSkips = 0;
        hasSunk = false;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 1f;
    }

    void Update()
    {
        if (!isLaunched || hasSunk) return;

        // Su seviyesine değdi mi?
        if (transform.position.y <= waterYLevel && rb.linearVelocity.y < 0)
        {
            float hSpeed = Mathf.Abs(rb.linearVelocity.x);

            if (hSpeed > minHorizontalSpeed && currentSkips < maxSkips)
                PerformSkip();
            else
                SinkStone();
        }

        // Suyun çok altına indi mi?
        if (transform.position.y < waterYLevel - 1.5f)
            SinkStone();
    }

    void PerformSkip()
    {
        currentSkips++;

        rb.linearVelocity = new Vector2(rb.linearVelocity.x * horizontalDecay, skipBounceForce);
        transform.position = new Vector3(transform.position.x, waterYLevel, 0);

        // Dalga efekti
        if (rippleEffect != null)
        {
            GameObject ripple = Instantiate(rippleEffect, transform.position, Quaternion.identity);
            Destroy(ripple, 1.5f);
        }

        // GameManager'a bildir
        if (gameManager != null) gameManager.OnStoneSkip(currentSkips);
    }

    void SinkStone()
    {
        if (hasSunk) return;
        hasSunk = true;

        // Su sıçrama efekti
        if (splashEffect != null)
        {
            GameObject splash = Instantiate(splashEffect, transform.position, Quaternion.identity);
            Destroy(splash, 2f);
        }

        rb.linearVelocity = new Vector2(0, -1f);
        rb.gravityScale = 0.3f;

        // GameManager'a bildir
        if (gameManager != null)
            gameManager.OnStoneSunk(transform.position.x, currentSkips);

        Destroy(gameObject, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("LilyPad") && isLaunched)
        {
            if (gameManager != null) gameManager.OnLilyPadHit();
            Destroy(other.gameObject);
        }
    }
}
