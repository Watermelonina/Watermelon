using UnityEngine;

/// <summary>
/// Taşı geri çekip bırakarak fırlatmayı sağlayan ana script.
/// LaunchPad objesine eklenir.
/// </summary>
public class LaunchController : MonoBehaviour
{
    [Header("Fırlatma Ayarları")]
    public float maxPullDistance = 3f;
    public float maxLaunchForce = 15f;
    public float minLaunchAngle = 15f;
    public float maxLaunchAngle = 75f;

    [Header("Referanslar")]
    public GameObject stonePrefab;
    public Transform launchPoint;

    private Vector3 pullStartPos;
    private Vector3 pullCurrentPos;
    private bool isPulling;
    private GameObject currentStone;
    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        SpawnStone();
    }

    void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began) StartPull(touch.position);
            else if (touch.phase == TouchPhase.Moved && isPulling) UpdatePull(touch.position);
            else if (touch.phase == TouchPhase.Ended && isPulling) LaunchStone();
        }
        else
        {
            if (Input.GetMouseButtonDown(0)) StartPull(Input.mousePosition);
            else if (Input.GetMouseButton(0) && isPulling) UpdatePull(Input.mousePosition);
            else if (Input.GetMouseButtonUp(0) && isPulling) LaunchStone();
        }
    }

    void SpawnStone()
    {
        if (currentStone != null) Destroy(currentStone);
        if (stonePrefab != null && launchPoint != null)
        {
            currentStone = Instantiate(stonePrefab, launchPoint.position, Quaternion.identity);
            currentStone.name = "Stone";
        }
    }

    void StartPull(Vector2 screenPos)
    {
        if (currentStone == null) return;
        isPulling = true;
        pullStartPos = screenPos;
        pullCurrentPos = screenPos;
    }

    void UpdatePull(Vector2 screenPos)
    {
        if (currentStone == null) return;
        pullCurrentPos = screenPos;
        Vector2 pull = (Vector2)pullStartPos - (Vector2)pullCurrentPos;
        float distance = Mathf.Clamp(pull.magnitude / 50f, 0f, maxPullDistance);
        float rawAngle = Mathf.Atan2(pull.y, Mathf.Abs(pull.x)) * Mathf.Rad2Deg;
        float angle = Mathf.Clamp(rawAngle, minLaunchAngle, maxLaunchAngle);

        float visualPull = distance * 0.3f;
        Vector3 offset = new Vector3(-visualPull, -visualPull * 0.5f, 0);
        currentStone.transform.position = launchPoint.position + offset;

        float stretch = 1f + (distance / maxPullDistance) * 0.3f;
        float squash = 1f - (distance / maxPullDistance) * 0.25f;
        currentStone.transform.localScale = new Vector3(0.5f * squash, 0.5f * stretch, 1f);
    }

    void LaunchStone()
    {
        if (currentStone == null) { isPulling = false; return; }
        isPulling = false;

        Vector2 pull = (Vector2)pullStartPos - (Vector2)pullCurrentPos;
        float distance = Mathf.Clamp(pull.magnitude / 50f, 0f, maxPullDistance);
        float rawAngle = Mathf.Atan2(pull.y, Mathf.Abs(pull.x)) * Mathf.Rad2Deg;
        float angle = Mathf.Clamp(rawAngle, minLaunchAngle, maxLaunchAngle);

        Vector2 direction = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        float force = (distance / maxPullDistance) * maxLaunchForce;

        Rigidbody2D rb = currentStone.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.gravityScale = 1f;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * force, ForceMode2D.Impulse);
        }

        currentStone.transform.localScale = new Vector3(0.5f, 0.5f, 1f);

        StoneController stoneCtrl = currentStone.GetComponent<StoneController>();
        if (stoneCtrl != null) stoneCtrl.OnLaunched();

        currentStone = null;
        Invoke(nameof(SpawnStone), 2f);
    }
}
