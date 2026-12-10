using System.Collections;
using UnityEngine;

public class MonsterAttacker : MonoBehaviour
{
    [SerializeField, Min(0)] private float attackDamage = 10f;
    [SerializeField] private NormalAttack projectilePrefab;
    [SerializeField] private Sprite projectileSprite;
    [SerializeField, Min(0.5f)] private float shootInterval = 2.5f;
    private bool attacking;
    private PlayerGuitar target;
    private Collider2D targetCollider;
    private Collider2D ownCollider;
    private MonsterHealth health;
    private MonsterAnimation animation;
    private PlayerGuitar player;
    private Camera gameCamera;
    private float nextShotTime;
    private LevelManager levelManager;

    private void Awake()
    {
        ownCollider = GetComponent<Collider2D>();
        health = GetComponent<MonsterHealth>();
        animation = GetComponent<MonsterAnimation>();
        levelManager = GetComponentInParent<LevelManager>();
        player = levelManager.GetComponentInChildren<PlayerGuitar>();
        gameCamera = Camera.main;
        nextShotTime = Time.time + Random.Range(0.8f, 1.3f);
    }

    private void Update()
    {
        if (projectilePrefab == null || attacking || Time.time < nextShotTime || player == null || health.IsDead) return;
        if (transform.position.y <= player.transform.position.y + 1.5f) return;
        Vector3 viewport = gameCamera.WorldToViewportPoint(transform.position);
        if (viewport.z <= 0 || viewport.y < 0 || viewport.y > 1) return;
        attacking = true;
        StartCoroutine(Shoot());
    }

    private IEnumerator Shoot()
    {
        yield return animation.PlayAttack(FireProjectile);
        attacking = false;
        nextShotTime = Time.time + shootInterval;
    }

    private void FireProjectile()
    {
        if (health.IsDead) return;
        levelManager.PlayFireballSound();
        var shot = Instantiate(projectilePrefab, transform.position + Vector3.down * 0.7f,
            projectilePrefab.transform.rotation, transform.parent);
        shot.InitializeEnemy(attackDamage, projectileSprite);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || attacking) return;
        var guitar = other.GetComponentInParent<PlayerGuitar>();
        if (guitar == null) return;
        attacking = true;
        target = guitar;
        targetCollider = other;
        StartCoroutine(Attack());
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        OnTriggerEnter2D(other);
    }

    private IEnumerator Attack()
    {
        yield return animation.PlayAttack(Strike);
        Destroy(gameObject);
    }

    private void Strike()
    {
        if (!health.IsDead && target != null && targetCollider != null && ownCollider.IsTouching(targetCollider))
            target.TakeDamage(attackDamage);
    }
}
