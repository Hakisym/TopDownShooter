using System;
using TMPro;
using UnityEngine;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] TextMeshProUGUI healthText;

    void OnEnable() {
        playerHealth.OnHealthChange += UpdateHealthText;
    }

    void OnDisable() {
        playerHealth.OnHealthChange -= UpdateHealthText;
    }

    void Start() {
        UpdateHealthText(playerHealth.CurrentHealth, playerHealth.MaxHealth);
    }

    void UpdateHealthText(float cur, float max) {
        healthText.text = cur.ToString("F0");
    }
}