using System.Collections;
using UnityEngine;

public class GunScript : MonoBehaviour
{
    // =========================
    // FIRE SETTINGS
    // =========================

    public float fireRate = 10f;
    private float nextBullet = 0f;

    // =========================
    // AMMO SETTINGS
    // =========================

    public int maxAmmo = 10;
    private int currentAmmo;

    private bool isReloading = false;

    // =========================
    // VISUAL EFFECTS
    // =========================

    public ParticleSystem muzzleFlash;

    // =========================
    // RELOAD SETTINGS
    // =========================

    public float reloadTime = 1f;

    // =========================
    // SCOPE SETTINGS
    // =========================

    public bool isScoped = false;
    public Camera fpsCam;

    // =========================
    // DAMAGE SETTINGS
    // =========================

    public float damage = 50f;
    public float range = 100f;

    // =========================
    // AUDIO
    // =========================

    public AudioSource gunAudio;

    // =========================
    // INTERNAL REFERENCES
    // =========================

    private Animator animator;

    // =========================
    // UNITY METHODS
    // =========================

    private void Start()
    {
        animator = GetComponent<Animator>();
        currentAmmo = maxAmmo;

        // Ensure muzzle flash is stopped at start
        if (muzzleFlash != null)
            muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void Update()
    {
        // Block input during pause or game over
        if (GameOverManager.isGameOver || PauseManager.isPausedGlobal) return;

        // Stop shooting while reloading
        if (isReloading)
            return;

        // Auto reload when ammo is empty
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
            return;
        }

        // Toggle scope on right mouse click
        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            isScoped = !isScoped;

            if (animator != null)
                animator.SetBool("Scope", isScoped);

            if (fpsCam != null)
                fpsCam.fieldOfView = isScoped ? 45f : 60f;
        }

        // Shoot on mouse button release with fire rate control
        if (Input.GetButtonUp("Fire1") && Time.time >= nextBullet)
        {
            nextBullet = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    // =========================
    // SHOOTING LOGIC
    // =========================

    void Shoot()
    {
        // Extra safety check
        if (GameOverManager.isGameOver || PauseManager.isPausedGlobal) return;

        if (isReloading || currentAmmo <= 0)
            return;

        // Reduce ammo
        currentAmmo--;

        // Play muzzle flash effect
        if (muzzleFlash != null)
            muzzleFlash.Play();

        // Play gun sound
        if (gunAudio != null && gunAudio.clip != null)
            gunAudio.PlayOneShot(gunAudio.clip);

        RaycastHit hit;

        // Raycast from camera forward direction
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
          

            // Check if hit object is an enemy
            Enemy enemy = hit.transform.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.GetDamage(damage);
            }
        }
    }

    // =========================
    // RELOAD SYSTEM
    // =========================

    IEnumerator Reload()
    {
        isReloading = true;

        // Play reload animation
        if (animator != null)
            animator.SetBool("Reload", true);

        // Wait for reload time
        yield return new WaitForSeconds(reloadTime);

        // Stop reload animation
        if (animator != null)
            animator.SetBool("Reload", false);

        // Reset ammo
        currentAmmo = maxAmmo;
        isReloading = false;
    }

    // =========================
    // CLEANUP
    // =========================

    void OnDisable()
    {
        // Stop muzzle flash
        if (muzzleFlash != null)
            muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Stop gun audio
        if (gunAudio != null)
            gunAudio.Stop();

        // Reset scope state
        isScoped = false;

        if (fpsCam != null)
            fpsCam.fieldOfView = 60f;
    }
}