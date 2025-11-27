using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There's more than one PlayerHealth! " + transform + " - " + Instance);
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    [SerializeField] private int maxHealth;
    [SerializeField] private TextMeshProUGUI healthText;
    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
        healthText.text = $"Vidas: {currentHealth}";
    }

    public void TakeDamage()
    {
        currentHealth -= 1;
        healthText.text = $"Vidas: {currentHealth}";

        if (currentHealth <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }

    public int GetHealth()
    {
        return currentHealth;
    }
}
