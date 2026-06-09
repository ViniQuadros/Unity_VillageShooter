using TMPro;
using UnityEngine;

public class PlayerHealth : Health
{
    public TextMeshProUGUI healthText;

    public override void Start()
    {
        base.Start();
        currentHealth = maxHealth;
        UpdateHealthText();
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        UpdateHealthText();
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        UpdateHealthText();
    }

    void UpdateHealthText()
    {
        healthText.text = currentHealth.ToString();
    }
}
