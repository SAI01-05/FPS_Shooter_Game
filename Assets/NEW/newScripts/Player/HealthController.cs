using UnityEngine;
using UnityEngine.UI;

public class HealthController : MonoBehaviour
{
    [Header("References")]
    public GameOverManager gameOverManager;

    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("Healing Settings")]
    public float healDelay = 5f;
    public float healSpeed = 10f;

    private float lastDamageTime;
    private bool isDead = false;

    [Header("UI")]
    public Slider healthSlider;

    [Header("Flash Settings")]
    public Image damageFlashImage;
    public float flashFadeSpeed = 2f;
    public float damageFlashAlpha = 0.6f;
    public float healFlashAlpha = 0.3f;
    public Color healColor = Color.green;

    private float currentFlashAlpha = 0f;
    private Color flashColor = Color.clear;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip damageSound;
    public AudioClip healSound;
    public AudioClip deathSound;

    private float lastHealSoundTime;
    public float healSoundDelay = 1f;

    void Start()
    {
        // Initialize health and slider
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        // Auto Heal if not dead and delay passed
        if (!isDead && Time.time > lastDamageTime + healDelay && currentHealth < maxHealth)
        {
            Heal();
        }

        // Update UI
        if (healthSlider != null)
            healthSlider.value = currentHealth;

        // Update flash overlay
        UpdateFlash();
    }

    // Call this to apply damage to player
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        lastDamageTime = Time.time;

        // Flash red
        flashColor = Color.red;
        currentFlashAlpha = damageFlashAlpha;

        // Play damage sound
        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }

        if (currentHealth <= 0f)
            Die();
    }

    // Heal player gradually
    void Heal()
    {
        currentHealth += healSpeed * Time.deltaTime;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        flashColor = healColor;
        currentFlashAlpha = healFlashAlpha;

        // Play heal sound with delay
        if (audioSource != null && healSound != null && Time.time > lastHealSoundTime + healSoundDelay)
        {
            audioSource.PlayOneShot(healSound);
            lastHealSoundTime = Time.time;
        }
    }

    // Update damage/heal flash
    void UpdateFlash()
    {
        if (damageFlashImage == null) return;

        currentFlashAlpha = Mathf.Lerp(currentFlashAlpha, 0f, flashFadeSpeed * Time.deltaTime);

        damageFlashImage.color = new Color(
            flashColor.r,
            flashColor.g,
            flashColor.b,
            currentFlashAlpha
        );
    }

    // Handle player death
    void Die()
    {
        if (isDead) return;

        isDead = true;
        currentHealth = 0f;

        // Play death sound
        if (audioSource != null && deathSound != null)
        {
            audioSource.PlayOneShot(deathSound);
        }


        // Trigger Game Over UI
        if (gameOverManager != null)
        {
            gameOverManager.ShowGameOver();
        }
    }
}