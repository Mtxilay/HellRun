
using UnityEngine;
using UnityEngine.Serialization;

public class NormalAttack : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float Speed = 20f;
    [SerializeField, Min(0.1f)] private float maxLength = 15f;

    [SerializeField] private Sprite spriteD;
    [SerializeField] private Sprite spriteE;
    [FormerlySerializedAs("spriteF")]
    [SerializeField] private Sprite spriteB;
    [SerializeField] private Sprite spriteG;    
    [SerializeField] private Sprite spriteA;

    private Transform laser;
    private Vector3 origin;

    private float damage;
    private ChordType chord;
    private System.Action onMatchingHit;
    private bool enemyProjectile;
    private Vector2 direction = Vector2.up;

    private void Awake()
    {
        laser = this.gameObject.GetComponent<Transform>();
        if (laser == null)
        {
            Debug.LogError("NormalAttack needs a child SpriteRenderer.", this);
            enabled = false;
            return;
        }

        origin = transform.position;
        laser.transform.position = origin;
    }

    public void Initialize(float damage, ChordType chord, System.Action onMatchingHit = null)
    {
        this.damage = damage;
        this.chord = chord;
        this.onMatchingHit = onMatchingHit;
        Sprite sprite = GetSpriteForChord(chord);
        this.GetComponentInChildren<SpriteRenderer>().sprite = sprite != null ? sprite : spriteD;
    }

    public void InitializeEnemy(float damage, Sprite projectileSprite = null)
    {
        this.damage = damage;
        enemyProjectile = true;
        direction = Vector2.down;
        if (projectileSprite != null) GetComponentInChildren<SpriteRenderer>().sprite = projectileSprite;
    }

    private void Update()
    {
         AdvanceProjectile();
    }

    private void AdvanceProjectile()
    {
        float traveled = Vector2.Dot((Vector2)(laser.position - origin), direction);
        bool finished = traveled >= maxLength;

        // Both projectile types ignore colliders belonging to the wrong target.
        foreach (RaycastHit2D hit in Physics2D.RaycastAll(origin, direction, maxLength))
        {
            if (enemyProjectile)
            {
                var player = hit.collider.GetComponentInParent<PlayerGuitar>();
                if (player == null) continue;
                if (traveled < hit.distance) break;
                player.TakeDamage(damage);
            }
            else
            {
                var monster = hit.collider.GetComponentInParent<MonsterHealth>();
                if (monster == null) continue;
                if (traveled < hit.distance) break;
                if (!monster.IsDead && monster.Chord == chord) onMatchingHit?.Invoke();
                monster.onDamage(damage, chord);
            }
            finished = true;
            break;
        }

        laser.transform.position += Time.deltaTime * (Vector3)direction * Speed;

        if(finished)
        {
            enabled = false;
            Destroy(gameObject, 0.1f);
        }
    }

    private Sprite GetSpriteForChord(ChordType chord)
    {

        switch (chord)
        {
            case ChordType.D:
                return spriteD;
            case ChordType.E:
                return spriteE;
            case ChordType.B:
                return spriteB;
            case ChordType.G:
                return spriteG;
            case ChordType.A:
                return spriteA;
            default:
                Debug.LogWarning("Unknown chord type: " + chord);
                return null;
        }
    }
}
