using System;
using System.Collections;
using UnityEngine;

public class MonsterAnimation : MonoBehaviour
{
    public enum State { Idle, Windup, Strike }
    [SerializeField] private Sprite idle;
    [SerializeField] private Sprite attackWindup;
    [SerializeField] private Sprite attackStrike;
    [SerializeField, Min(0.01f)] private float windupDuration = 0.2f;
    [SerializeField, Min(0.01f)] private float strikeDuration = 0.18f;
    private SpriteRenderer spriteRenderer;
    public State CurrentState { get; private set; }

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnEnable()
    {
        CurrentState = State.Idle;
        spriteRenderer.sprite = idle;
    }

    public IEnumerator PlayAttack(Action strike)
    {
        CurrentState = State.Windup;
        spriteRenderer.sprite = attackWindup;
        yield return new WaitForSeconds(windupDuration);
        CurrentState = State.Strike;
        spriteRenderer.sprite = attackStrike;
        strike?.Invoke();
        yield return new WaitForSeconds(strikeDuration);
        CurrentState = State.Idle;
        spriteRenderer.sprite = idle;
    }
}
