using System.Collections;
using System.Collections.Generic;
using System.Security.AccessControl;
using UnityEngine;

public class Health : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;
    public AudioClip sfx;
    public HealthBarUI healthBarUI;
    // Start is called before the first frame update
    void Start()
    {
        currentHealth = maxHealth;
        healthBarUI.UpdateHealth(currentHealth,maxHealth);
    }
    public void TakeDamage(int damage)
    {
        PlayerController playerController = GetComponent<PlayerController>();
        if (playerController != null) playerController.OnHurt();
        currentHealth -= damage;
        healthBarUI.UpdateHealth(currentHealth, maxHealth);
        
        // DIE
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            SoundManager.Instance.PlaySFX(sfx);
            //if(playerController != null) playerController.Die();
            UIManager.Instance.ShowGameOver();
        }
    }
    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        healthBarUI.UpdateHealth(currentHealth, maxHealth);
    }
}