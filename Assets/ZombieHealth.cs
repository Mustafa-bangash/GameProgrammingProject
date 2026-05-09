using UnityEngine;
using UnityEngine.UI;

public class ZombieHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    public Slider healthBar;
    public Image fillImage;

    void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        UpdateColor();
    }

    // --- ADD THE TEST CODE HERE ---
    /*void Update()
    {
        // WARNING: Only use this for testing! 
        // It forces the bar to match the number you type in the Inspector.
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
            UpdateColor();
        }
    }
    // ------------------------------*/

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        if (healthBar != null)
            healthBar.value = currentHealth;

        UpdateColor();

        if (currentHealth == 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Zombie Died");

        Destroy(gameObject);
    }

    void UpdateColor()
    {
        float percent = (float)currentHealth / maxHealth;

        if (fillImage == null) return;

        if (percent > 0.6f)
        {
            fillImage.color = Color.green;
        }
        else if (percent > 0.3f)
        {
            fillImage.color = Color.yellow;
        }
        else
        {
            fillImage.color = Color.red;
        }
    }
}