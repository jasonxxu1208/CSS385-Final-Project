using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.Video;
using TMPro;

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
    public TextMeshProUGUI cargoText;
    private bool cargoFull => currentCargo >= maxCargo;

    [Header("Effects")]
    public GameObject explosionEffect;

    [Header("Portal Effects")]
    public VideoPlayer portalVideoPlayer;
    public AudioSource portalMusicSource;
    public AudioClip portalMusicClip;

    private bool controlsEnabled = true;

    public TextMeshProUGUI scoreText;
    public float score = 0f;

    [Header("Upgrade Multipliers")]
    public float movementBonusPerLevel = 0.10f;   // +10% per level
    public float shieldCooldownBonus = 0.10f;     // -10% cooldown per level
    public float shootingBonusPerLevel = 0.10f;   // +10% faster shooting per level
    public int cargoBonusPerLevel = 10;           // triangular growth: 10, +10, +20, +30, +40, ...

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f;

        ApplyUpgradeStats();
        // Setup cargo bar
        if (cargoText != null)
        cargoText.text = $"{currentCargo}/{maxCargo}";
        Debug.Log("=== PLAYER STATS AFTER APPLYUPGRADE ===");
        Debug.Log("Movement Speed: " + moveSpeed);
        Debug.Log("Fire Rate (Shooting Interval): " + fireRate);
        Debug.Log("Shield Interval: " + shieldRate);
        Debug.Log("Max Cargo: " + maxCargo);
        Debug.Log("Upgrade Levels -> Move: " + PlayerUpgrades.movementLevel +
                " | Shoot: " + PlayerUpgrades.shootLevel +
                " | Shield: " + PlayerUpgrades.shieldLevel +
                " | Cargo: " + PlayerUpgrades.cargoLevel);
        Debug.Log("=======================================");
        AudioManager.Instance.PlayGameMusic();
    }

    void Update()
    {
        if (!controlsEnabled) return;

        fireTimer += Time.deltaTime;
        shieldTimer += Time.deltaTime;
        score += Time.deltaTime * 10f;

        if (scoreText != null)
            scoreText.text = $"Score: {Mathf.FloorToInt(score)}";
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

        if (PlayerUpgrades.shieldLevel > 0 && kb.jKey.isPressed && shieldTimer >= shieldRate)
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
        PlayerUpgrades.components++;
        UpdateCargoText();

        if (cargoFull)
            DisableComponentColliders();
    }

    void UpdateCargoText()
    {
        if (cargoText != null)
            cargoText.text = $"{currentCargo}/{maxCargo}";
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

    public void ApplyUpgradeStats()
    {
        // Movement Upgrade
        moveSpeed = 4f * (1f + PlayerUpgrades.movementLevel * movementBonusPerLevel);

        // Shooting Upgrade
        fireRate = 0.5f * (1f - PlayerUpgrades.shootLevel * shootingBonusPerLevel);
        fireRate = Mathf.Max(0.1f, fireRate); // don't go below 0.1 sec

        // Shield Upgrade
        if (PlayerUpgrades.shieldLevel == 0)
        {
            shieldRate = 999f;   // disables shield
        }
        else
        {
            float cooldownReduction = (PlayerUpgrades.shieldLevel - 1) * shieldCooldownBonus;
            shieldRate = 5f * (1f - cooldownReduction);
            shieldRate = Mathf.Max(1f, shieldRate); // don't reduce below 1 sec
        }

        // Cargo Upgrade
        int baseCargo = 10;

        // triangular growth: 10, +10, +20, +30, +40, ...
        int triangularIncrease = PlayerUpgrades.cargoLevel * (PlayerUpgrades.cargoLevel + 1) / 2;

        maxCargo = baseCargo + cargoBonusPerLevel * triangularIncrease;
    }
}