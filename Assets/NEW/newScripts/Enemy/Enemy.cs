using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    // =========================
    // BASIC STATS
    // =========================

    public float health = 100f;

    // =========================
    // COMPONENT REFERENCES
    // =========================

    private StateMachine stateMachine;
    private NavMeshAgent agent;
    private GameObject player;

    // Public accessors
    public NavMeshAgent Agent { get => agent; }
    public GameObject Player { get => player; }

    public EnemyPath path;

    // =========================
    // VISION SETTINGS
    // =========================

    [Header("Sight Values")]
    public float sightDistance = 20f;
    public float fieldofview = 85f;
    public float eyeHeight;

    [Header("Vision Mask")]
    public LayerMask visionMask;

    // =========================
    // WEAPON SETTINGS
    // =========================

    [Header("Weapon Values")]
    public Transform gunBarrel;
    [Range(0.1f, 10f)]
    public float fireRate;

    // =========================
    // AUDIO
    // =========================

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip shootSound;

    // =========================
    // DEBUG
    // =========================

    [SerializeField]
    private string currentState;

    // =========================
    // BOSS SETTINGS
    // =========================

    [Header("Boss Settings")]
    public bool isBoss = false;
    public GameObject missionUI;
    public AudioClip missionSound;

    // =========================
    // INTERNAL STATE
    // =========================

    private bool isDead = false; // prevents multiple death calls

    // =========================
    // UNITY METHODS
    // =========================

    void Start()
    {
        // Get required components
        stateMachine = GetComponent<StateMachine>();
        agent = GetComponent<NavMeshAgent>();

        // Initialize state machine
        if (stateMachine != null)
            stateMachine.Initialise();

        // Find player by tag
        player = GameObject.FindGameObjectWithTag("Player");

        // Hide mission UI at start
        if (missionUI != null)
            missionUI.SetActive(false);
    }

    void Update()
    {
        // Stop enemy if player is missing
        if (player == null)
        {
            if (agent != null)
                agent.isStopped = true;

            return;
        }

        // Update current state name (for debugging)
        if (stateMachine != null && stateMachine.activeState != null)
        {
            currentState = stateMachine.activeState.ToString();
        }
    }

    // =========================
    // DAMAGE SYSTEM
    // =========================

    public void GetDamage(float amount)
    {
        // Prevent damage after death
        if (isDead) return;

        health -= amount;

        // Check for death
        if (health <= 0f)
        {
            isDead = true;

            if (isBoss)
            {
                StartCoroutine(BossDie());
            }
            else
            {
                Die();
            }
        }
    }

    // Normal enemy death
    void Die()
    {
        Destroy(gameObject);
    }

    // Boss death sequence
    IEnumerator BossDie()
    {
      
        // Stop movement
        if (agent != null)
            agent.isStopped = true;

        // Disable AI
        if (stateMachine != null)
            stateMachine.enabled = false;

        //  ONLY FOR BOSS: Trigger mission complete sequence
        Time.timeScale = 1f;
        PauseManager.isPausedGlobal = false;
        GameOverManager.isGameOver = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Show mission complete UI
        if (missionUI != null)
            missionUI.SetActive(true);

        // Play mission complete sound
        if (audioSource != null && missionSound != null)
            audioSource.PlayOneShot(missionSound);

        // Wait before loading menu
        yield return new WaitForSeconds(3f);

        // Load main menu scene
        SceneManager.LoadScene("MainMenu");

        // Destroy boss object
        Destroy(gameObject);
    }

    // =========================
    // VISION SYSTEM
    // =========================

    public bool CanSeePlayer()
    {
        if (player == null) return false;

        // Calculate origin and target positions
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.transform.position;

        float distance = Vector3.Distance(origin, target);

        // Check distance limit
        if (distance > sightDistance)
            return false;

        // Calculate direction
        Vector3 direction = (target - origin).normalized;

        // Check field of view angle
        float angle = Vector3.Angle(direction, transform.forward);
        if (angle > fieldofview)
            return false;

        RaycastHit hit;

        // Raycast to check line of sight
        if (Physics.Raycast(origin, direction, out hit, sightDistance, ~0, QueryTriggerInteraction.Collide))
        {
            // If ray does not hit player, vision is blocked
            if (!hit.transform.CompareTag("Player"))
            {
                Debug.DrawRay(origin, direction * distance, Color.red);
                return false;
            }
        }

        // Player is visible
        Debug.DrawRay(origin, direction * distance, Color.green);
        return true;
    }

    // =========================
    // AUDIO METHODS
    // =========================

    public void PlayShootSound()
    {
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
    }
}