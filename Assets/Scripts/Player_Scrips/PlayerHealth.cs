using UnityEngine;
using UnityEngine.UI;

public class Playerhealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Image HealthFill;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     currentHealth = maxHealth;
        Debug.Log("Player Health: " + currentHealth + "/" + maxHealth);
        UpdateHealthUI();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            TakeDamage(10);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Player took " + damage + " damage. Current Health: " + currentHealth + "/" + maxHealth);

        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Debug.Log("Player has died.... Aww shame");
        // Add death logic here (e.g., respawn, game over screen)
    }

    void UpdateHealthUI()
    {
        HealthFill.fillAmount = (float)currentHealth / maxHealth;
    }
}
