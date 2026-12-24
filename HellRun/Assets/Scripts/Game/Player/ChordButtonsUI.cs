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
    private Graphic[][] graphics;
    private Color[][] normalColors;
    private readonly Queue<ChordType> messages = new Queue<ChordType>();
    private Coroutine notification;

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
        Refresh();
        unlockText.transform.parent.gameObject.SetActive(false);
    }
    private void OnDisable()
    {
        levelManager.OnChordUnlocked -= Unlock;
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
            buttons[i].interactable = unlocked;
            for (int j = 0; j < graphics[i].Length; j++)
            {
                var color = normalColors[i][j];
                graphics[i][j].color = unlocked ? color : new Color(color.r * .25f, color.g * .25f, color.b * .25f, color.a);
            }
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
