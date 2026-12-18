
using UnityEngine;

public class PlayerPowerUps : MonoBehaviour
{
    [Header("Shield")]
    [SerializeField] GameObject shieldVisual;
    [SerializeField] float shieldDuration = 8f;

    [Header("Triple Shot")]
    [SerializeField] float tripleShotDuration = 10f;

    [Header("Rapid Fire")]
    [SerializeField] float rapidFireDuration = 8f;
    [SerializeField] float rapidFireInterval = 0.12f;

    bool shieldActive;
    bool tripleShotActive;
    bool rapidFireActive;

    float shieldTimer;
    float tripleShotTimer;
    float rapidFireTimer;

    void Start()
    {
        if (shieldVisual != null)
            shieldVisual.SetActive(false);
    }

    void Update()
    {
        // Control del escudo.
        if (shieldActive)
        {
            shieldTimer -= Time.deltaTime;

            if (shieldTimer <= 0)
            {
                shieldActive = false;

                if (shieldVisual != null)
                    shieldVisual.SetActive(false);
            }
        }

        // Control del disparo triple.
        if (tripleShotActive)
        {
            tripleShotTimer -= Time.deltaTime;

            if (tripleShotTimer <= 0)
                tripleShotActive = false;
        }

        // Control del disparo rápido.
        if (rapidFireActive)
        {
            rapidFireTimer -= Time.deltaTime;

            if (rapidFireTimer <= 0)
                rapidFireActive = false;
        }
    }

    public void ApplyPowerUp(PowerUpType type)
    {
        switch (type)
        {
            case PowerUpType.Shield:
                shieldActive = true;
                shieldTimer = shieldDuration;

                if (shieldVisual != null)
                    shieldVisual.SetActive(true);
                break;

            case PowerUpType.TripleShot:
                tripleShotActive = true;
                tripleShotTimer = tripleShotDuration;
                break;

            case PowerUpType.RapidFire:
                rapidFireActive = true;
                rapidFireTimer = rapidFireDuration;
                break;

            case PowerUpType.ExtraLife:
                GameManager.GetInstance().AddLife();
                break;
        }
    }

    public bool HasShield()
    {
        return shieldActive;
    }

    public bool HasTripleShot()
    {
        return tripleShotActive;
    }

    public float GetShootInterval()
    {
        return rapidFireActive ? rapidFireInterval : 0.25f;
    }
}
