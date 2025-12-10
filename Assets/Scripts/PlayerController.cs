using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.Video;

public class PlayerController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainPanel;
    [Header("Movement")]
    public float moveSpeed = 4f;
    private Rigidbody2D rb;
    private Vector2 moveInput;

    [Header("Combat")]
    public GameObject bulletPrefab;
    public Transform gunPoint;
    public float bulletSpeed = 10f;
    public float fireRate = 0.5f;
    private float fireTimer = 0f;

    [Header("Shield")]
    public GameObject shieldPrefab;
    public Transform shieldPoint;
    public float shieldRate = 5f;
    private float shieldTimer = 0f;

    [Header("Cargo")]
    public int maxCargo = 10;
    private int currentCargo = 0;
    public ProgressBar cargoBar;   // Assigned in inspector
    private bool cargoFull => currentCargo >= maxCargo;

    [Header("Effects")]
    public GameObject explosionEffect;

    [Header("Portal Effects")]
    public VideoPlayer portalVideoPlayer;
    public AudioSource portalMusicSource;
    public AudioClip portalMusicClip;
    public AudioSource backgroundMusic;

    private bool controlsEnabled = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;

        // Setup cargo bar
        if (cargoBar != null)
        {
            cargoBar.lowValue = 0;
            cargoBar.highValue = maxCargo;
            cargoBar.value = 0;
            cargoBar.title = $"Cargo: {currentCargo}/{maxCargo}";
        }
    }

    void Update()
    {
        if (!controlsEnabled) return;

        fireTimer += Time.deltaTime;
        shieldTimer += Time.deltaTime;

        HandleMovementInput();
        HandleActions();
    }

    void FixedUpdate()
    {
        if (!controlsEnabled) return;

        float speedMultiplier = 1f - ((float)currentCargo / maxCargo) * 0.5f;
        rb.linearVelocity = moveInput * moveSpeed * speedMultiplier;
    }

    // player input
    void HandleMovementInput()
    {
        moveInput = Vector2.zero;

        var kb = Keyboard.current;
        if (kb.wKey.isPressed) moveInput.y += 1;
        if (kb.sKey.isPressed) moveInput.y -= 1;
        if (kb.aKey.isPressed) moveInput.x -= 1;
        if (kb.dKey.isPressed) moveInput.x += 1;

        moveInput.Normalize();
    }

    void HandleActions()
    {
        var kb = Keyboard.current;

        if (kb.spaceKey.isPressed && fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }

        if (kb.jKey.isPressed && shieldTimer >= shieldRate)
        {
            ActivateShield();
            shieldTimer = 0f;
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null || gunPoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, gunPoint.position, gunPoint.rotation);
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        if (rbBullet != null)
            rbBullet.linearVelocity = gunPoint.up * bulletSpeed;
    }

    void ActivateShield()
    {
        if (shieldPrefab == null || shieldPoint == null) return;

        GameObject shield = Instantiate(shieldPrefab, shieldPoint.position, shieldPoint.rotation);
        shield.transform.SetParent(shieldPoint);
    }

    // collision logic
    void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
        Time.timeScale = 0f;

        // Show main panel
        if (mainPanel != null)
            mainPanel.SetActive(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Component"))
        {
            CollectComponent(other.gameObject);
            return;
        }

        if (other.CompareTag("Portal"))
        {
            StartPortalSequence();
        }
    }

    // cargo
    void CollectComponent(GameObject component)
    {
        if (cargoFull) return;

        currentCargo++;
        component.SetActive(false);

        UpdateCargoBar();

        if (cargoFull)
            DisableComponentColliders();
    }

    void UpdateCargoBar()
    {
        if (cargoBar != null)
        {
            cargoBar.value = currentCargo;
            cargoBar.title = $"Cargo: {currentCargo}/{maxCargo}";
        }
    }

    void DisableComponentColliders()
    {
        foreach (GameObject comp in GameObject.FindGameObjectsWithTag("Component"))
        {
            Collider2D col = comp.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
        }
    }

    // portal transition
    void StartPortalSequence()
    {
        controlsEnabled = false;
        rb.linearVelocity = Vector2.zero;
        Time.timeScale = 0f;

        // if (backgroundMusic != null && backgroundMusic.isPlaying)
        //     backgroundMusic.Stop();

        // if (portalMusicSource != null && portalMusicClip != null)
        //     portalMusicSource.PlayOneShot(portalMusicClip);

        // if (portalVideoPlayer != null)
        //     portalVideoPlayer.Play();

        // StartCoroutine(DelayedPortalExit(3f));
        SceneManager.LoadScene("UpgradeScene");
    }

    IEnumerator DelayedPortalExit(float sec)
    {
        yield return new WaitForSecondsRealtime(sec);
        SceneManager.LoadScene("UpgradeScene");
    }
}