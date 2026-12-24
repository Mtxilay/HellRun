using UnityEngine;

public class PlayerRunAnimation : MonoBehaviour
{
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private Sprite leftFoot;
    [SerializeField] private Sprite rightFoot;
    [SerializeField] private Sprite idle;
    [SerializeField, Min(0.01f)] private float frameInterval = 0.14f;
    [SerializeField, Min(0.1f)] private float hitReactionDuration = 2;
    [SerializeField, Min(1)] private float blinkRate = 5;
    private float timer;
    private bool rightFootForward;
    private PlayerGuitar guitar;
    private PlayerRage rage;
    private Color originalColor;
    private float lastDurability;
    private float hitUntil;
    private bool wasBlinking;
    public bool IsReacting => Time.time < hitUntil;

    private void Awake()
    {
        guitar = GetComponentInParent<PlayerGuitar>();
        rage = GetComponentInParent<PlayerRage>();
        originalColor = playerRenderer.color;
    }

    private void OnEnable()
    {
        lastDurability = guitar.CurrentDurability;
        guitar.OnDurabilityDamage += OnDurabilityChanged;
        timer = 0;
        rightFootForward = false;
        if (playerRenderer != null && leftFoot != null) playerRenderer.sprite = leftFoot;
    }

    private void Start()
    {
        lastDurability = guitar.CurrentDurability;
    }

    private void OnDurabilityChanged(float durability)
    {
        if (durability < lastDurability) hitUntil = Time.time + hitReactionDuration;
        lastDurability = durability;
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < frameInterval) return;
        timer %= frameInterval;
        rightFootForward = !rightFootForward;
        playerRenderer.sprite = rightFootForward ? rightFoot : leftFoot;
    }

    private void LateUpdate()
    {
        if (IsReacting)
        {
            wasBlinking = true;
            playerRenderer.color = Mathf.Sin(Time.time * blinkRate * Mathf.PI * 2) >= 0
                ? new Color(1, 0.15f, 0.15f) : originalColor;
        }
        else if (wasBlinking)
        {
            if (rage == null || !rage.IsActive) playerRenderer.color = originalColor;
            wasBlinking = false;
        }
    }

    private void OnDisable()
    {
        guitar.OnDurabilityDamage -= OnDurabilityChanged;
        if (playerRenderer != null) playerRenderer.color = originalColor;
        if (playerRenderer != null && idle != null) playerRenderer.sprite = idle;
    }
}
