using System;
using UnityEngine;

public class PlayerVisualEffect : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] GameObject deathEffect;
    [SerializeField] Transform effectSpawnPoint;

    void Start() {
        playerHealth.OnDied += SpawnDeathParticles;
    }

    void SpawnDeathParticles() {
        Instantiate(deathEffect, effectSpawnPoint.position, Quaternion.identity);
    }
}