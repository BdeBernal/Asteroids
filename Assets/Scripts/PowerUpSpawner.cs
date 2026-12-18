
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Power-Ups")]
    [SerializeField] GameObject[] powerUps;

    [Header("Spawn Settings")]
    [SerializeField] float spawnInterval = 12f;
    [SerializeField] float minX = -2.5f;
    [SerializeField] float maxX = 2.5f;
    [SerializeField] float spawnY = 6f;

    float timer;

    void Update()
    {
        if (GameManager.GetInstance().IsPaused() ||
            GameManager.GetInstance().IsGameOver())
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0;
            SpawnPowerUp();
        }
    }

    void SpawnPowerUp()
    {
        if (powerUps == null || powerUps.Length == 0)
            return;

        int randomIndex = Random.Range(0, powerUps.Length);

        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnY,
            0
        );

        Instantiate(
            powerUps[randomIndex],
            spawnPosition,
            Quaternion.identity
        );
    }
}
