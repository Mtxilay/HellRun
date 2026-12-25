using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChordButtonsUI : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Button[] buttons;
    [SerializeField] private TMP_Text unlockText;
    [SerializeField] private PlayerAttacker playerAttacker;
    [SerializeField] private TMP_Text cooldownText;
    private Graphic[][] graphics;
    private Color[][] normalColors;
    private readonly Queue<ChordType> messages = new Queue<ChordType>();
    private Coroutine notification;
    private Coroutine cooldownAnimation;
    private bool coolingDown;

    private void Awake()
    {
        graphics = new Graphic[buttons.Length][];
        normalColors = new Color[buttons.Length][];
        for (int i = 0; i < buttons.Length; i++)
        {
            graphics[i] = buttons[i].GetComponentsInChildren<Graphic>(true);
            normalColors[i] = new Color[graphics[i].Length];
            for (int j = 0; j < graphics[i].Length; j++) normalColors[i][j] = graphics[i][j].color;
        }
    }
    private void OnEnable()
    {
        levelManager.OnChordUnlocked += Unlock;
        if (playerAttacker != null) playerAttacker.OnCooldownChanged += SetCooldown;
        SetCooldown(playerAttacker != null && playerAttacker.IsCoolingDown);
        unlockText.transform.parent.gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        levelManager.OnChordUnlocked -= Unlock;
        if (playerAttacker != null) playerAttacker.OnCooldownChanged -= SetCooldown;
        if (cooldownAnimation != null) StopCoroutine(cooldownAnimation);
        cooldownAnimation = null;
        if (cooldownText != null) cooldownText.gameObject.SetActive(false);
        if (notification != null) StopCoroutine(notification);
        notification = null;
        messages.Clear();
        if (unlockText != null) unlockText.transform.parent.gameObject.SetActive(false);
    }
    private void Refresh()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            bool unlocked = levelManager.IsChordUnlocked((ChordType)i);
            buttons[i].interactable = unlocked && !coolingDown;
            float brightness = !unlocked ? .25f : coolingDown ? .45f : 1;
            for (int j = 0; j < graphics[i].Length; j++)
            {
                var color = normalColors[i][j];
                graphics[i][j].color = new Color(color.r * brightness, color.g * brightness, color.b * brightness, color.a);
            }
        }
    }
    private void SetCooldown(bool active)
    {
        coolingDown = active;
        if (cooldownAnimation != null) StopCoroutine(cooldownAnimation);
        cooldownAnimation = null;
        if (cooldownText != null)
        {
            cooldownText.gameObject.SetActive(active);
            cooldownText.rectTransform.localScale = Vector3.one;
            if (active) cooldownAnimation = StartCoroutine(PulseCooldown());
        }
        Refresh();
    }
    private IEnumerator PulseCooldown()
    {
        while (coolingDown)
        {
            float pulse = Mathf.PingPong(Time.time * 4, 1);
            cooldownText.color = Color.Lerp(new Color(1, .18f, .04f), new Color(1, .85f, .15f), pulse);
            cooldownText.rectTransform.localScale = Vector3.one * Mathf.Lerp(1, 1.12f, pulse);
            yield return null;
        }
    }
    private void Unlock(ChordType chord)
    {
        Refresh();
        messages.Enqueue(chord);
        if (notification == null) notification = StartCoroutine(ShowMessages());
    }
    private IEnumerator ShowMessages()
    {
        while (messages.Count > 0)
        {
            unlockText.text = messages.Dequeue() + " CHORD UNLOCKED";
            unlockText.transform.parent.gameObject.SetActive(true);
            yield return new WaitForSeconds(2);
        }
        unlockText.transform.parent.gameObject.SetActive(false);
        notification = null;
    }
}
