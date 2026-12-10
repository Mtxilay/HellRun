using TMPro;
using UnityEngine;

public class RageVisuals : MonoBehaviour
{
    [SerializeField] private PlayerRage playerRage;
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private SpriteRenderer halo;
    [SerializeField] private SpriteRenderer[] flames;
    [SerializeField] private Sprite[] flameFrames;
    [SerializeField] private TMP_Text banner;
    private Color originalColor;
    private Vector3[] flameScales;
    private bool wasActive;
    private PlayerRunAnimation runAnimation;

    private void Awake()
    {
        originalColor = playerRenderer.color;
        runAnimation = playerRenderer.GetComponent<PlayerRunAnimation>();
        flameScales = new Vector3[flames.Length];
        for (int i = 0; i < flames.Length; i++) flameScales[i] = flames[i].transform.localScale;
    }

    private void OnEnable()
    {
        playerRage.OnChanged += Refresh;
        SetVisible(playerRage.IsActive);
    }

    private void OnDisable()
    {
        playerRage.OnChanged -= Refresh;
        SetVisible(false);
    }

    private void Refresh()
    {
        if (wasActive != playerRage.IsActive) SetVisible(playerRage.IsActive);
    }

    private void SetVisible(bool active)
    {
        wasActive = active;
        if (halo != null) halo.gameObject.SetActive(active);
        if (banner != null) banner.transform.parent.gameObject.SetActive(active);
        foreach (var flame in flames)
            if (flame != null) flame.gameObject.SetActive(active);
        if (playerRenderer != null) playerRenderer.color = originalColor;
    }

    private void LateUpdate()
    {
        if (!playerRage.IsActive) return;
        float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 9);
        if (runAnimation == null || !runAnimation.IsReacting)
            playerRenderer.color = Color.Lerp(originalColor, new Color(1, 0.8f, 0.35f), 0.2f + pulse * 0.15f);
        halo.color = new Color(1, 0.3f, 0.04f, 0.25f + pulse * 0.12f);
        for (int i = 0; i < flames.Length; i++)
        {
            flames[i].sprite = flameFrames[((int)(Time.time * 10) + i) % flameFrames.Length];
            flames[i].transform.localScale = flameScales[i] * (0.9f + 0.12f * Mathf.Sin(Time.time * 13 + i));
        }
        banner.rectTransform.localScale = Vector3.one * (1 + pulse * 0.04f);
    }
}
