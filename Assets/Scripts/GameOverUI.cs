using System;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] Transform container;
    [SerializeField] PlayerHealth playerHealth;

    void Awake() {
        container.gameObject.SetActive(false);
    }

    void OnEnable() {
        playerHealth.OnDied += HealthOnDied;
    }

    void OnDisable() {
        playerHealth.OnDied -= HealthOnDied;
    }

    void HealthOnDied() {
        container.gameObject.SetActive(true);
    }
}