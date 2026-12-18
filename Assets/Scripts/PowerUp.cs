
using UnityEngine;

public enum PowerUpType
{
    Shield,
    TripleShot,
    RapidFire,
    ExtraLife
}

public class PowerUp : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] PowerUpType type;
    [SerializeField] float speed = 2f;

    [Header("Animation")]
    [SerializeField] Sprite[] animationSprites;
    [SerializeField] float animationSpeed = 0.15f;

    SpriteRenderer spriteRenderer;
    float animationTimer;
    int currentFrame;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (animationSprites != null && animationSprites.Length > 0)
        {
            spriteRenderer.sprite = animationSprites[0];
        }
    }

    void Update()
    {
        // Movimiento vertical descendente.
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        // Destruir al salir de la pantalla.
        if (transform.position.y < -7f)
        {
            Destroy(gameObject);
        }

        // Animación de sprites.
        Animate();
    }

    void Animate()
    {
        if (animationSprites == null || animationSprites.Length == 0)
            return;

        animationTimer += Time.deltaTime;

        if (animationTimer >= animationSpeed)
        {
            animationTimer = 0;

            currentFrame++;

            if (currentFrame >= animationSprites.Length)
            {
                currentFrame = 0;
            }

            spriteRenderer.sprite = animationSprites[currentFrame];
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerPowerUps player = other.GetComponent<PlayerPowerUps>();

            if (player != null)
            {
                player.ApplyPowerUp(type);
                Destroy(gameObject);
            }
        }
    }
}
