using UnityEngine;

public class BulletGam105 : MonoBehaviour
{
    [Tooltip("Toc do di chuyen cua dan.")]
    [SerializeField] private float speed = 25f;
    [Tooltip("Thoi gian ton tai (giay).")]
    [SerializeField] private float lifetime = 3f;

    private Vector3 moveDirection;

    //Piecring support
    [SerializeField] private bool canPierce;
    public bool CanPierce => canPierce; // Accessor (public property) to read pierce status
    
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color piercingColor = Color.deepSkyBlue;

    private SpriteRenderer sr;
    private WeaponDamage weaponDamage;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        weaponDamage = GetComponent<WeaponDamage>(); // Get the WeaponDamage component
    }
    private void Start()
    {
        // Tu huy sau mot khoang thoi gian de toi uu
        Destroy(gameObject, lifetime);
        sr = GetComponent<SpriteRenderer>();
        
        //Enable piercing if that power is active at bullet spawn time
        if (PiercingPowerManager.Instance != null && PiercingPowerManager.Instance.IsActive)
        {
            // --- PIERCING BULLET SETUP ---
            canPierce = true;
            if (sr != null) sr.color = piercingColor;
            
            // Tell WeaponDamage NOT to destroy this bullet on hit
            if (weaponDamage != null)
            {
                weaponDamage.destroyOnHit = false;
            }
        }
        else
        {
            // --- NORMAL BULLET SETUP ---
            canPierce = false;
            if (sr != null) sr.color = normalColor;
            // DEFAULT BEHAVIOUR (Destroy bullet on hit)
            if (weaponDamage != null)
            {
                weaponDamage.destroyOnHit = true;
            }
        }
    }

    private void Update()
    {
        // Di chuyen dan theo huong da duoc gan
        transform.Translate(moveDirection * (speed * Time.deltaTime));
    }

    // Ham nay duoc goi tu PlayerGun de gan huong
    public void SetHuong(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }
    // COMMENTED OUT FOR PIERCING POWER-UP TO WORK:
    // private void OnTriggerEnter2D(Collider2D collision)
    // {
    //     if (collision.CompareTag("Enemy"))
    //     {
    //         // Damage logic goes here
    //         if (!canPierce)
    //         {
    //             Destroy(gameObject);
    //         }
    //     }
    //
    //     else if (!collision.isTrigger && !collision.CompareTag("Player"))
    //     {
    //         Destroy(gameObject);
    //     }
    // }

    public void SetPiercing(bool piercingEnabled)
    {
        canPierce = piercingEnabled;
        if (sr != null) sr.color = piercingEnabled ? piercingColor : normalColor;
    }
}
