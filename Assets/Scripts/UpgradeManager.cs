using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UpgradeManager : MonoBehaviour
{
    [Header("Movement Speed")]
    public Image[] moveSquares; 
    public TextMeshProUGUI moveCostText;
    public Button moveUpgradeButton;

    [Header("Shield Interval")]
    public Image[] shieldSquares;
    public TextMeshProUGUI shieldCostText;
    public Button shieldUpgradeButton;

    [Header("Shooting Interval")]
    public Image[] shootSquares;
    public TextMeshProUGUI shootCostText;
    public Button shootUpgradeButton;

    [Header("Cargo Capacity")]
    public Image[] cargoSquares;
    public Button cargoButton;
    public TextMeshProUGUI cargoCostText;

    [Header("Buttons")]
    public Button saveAndReturnButton;
    public Button continueButton;

    [Header("Currency UI")]
    public TextMeshProUGUI currencyText;
    private void Start()
    {
        UpdateUI();
        currencyText.text = "x " + PlayerUpgrades.components;
        moveUpgradeButton.onClick.AddListener(() => Upgrade(ref PlayerUpgrades.movementLevel, moveSquares, moveCostText));
        shieldUpgradeButton.onClick.AddListener(() => Upgrade(ref PlayerUpgrades.shieldLevel, shieldSquares, shieldCostText));
        shootUpgradeButton.onClick.AddListener(() => Upgrade(ref PlayerUpgrades.shootLevel, shootSquares, shootCostText));
        cargoButton.onClick.AddListener(() => Upgrade(ref PlayerUpgrades.cargoLevel, cargoSquares, cargoCostText));

        saveAndReturnButton.onClick.AddListener(SaveAndReturn);
        continueButton.onClick.AddListener(ContinueGame);
        AudioManager.Instance.PlayMenuMusic();
    }

    void Upgrade(ref int level, Image[] squares, TextMeshProUGUI costText)
    {
        int cost = GetCost(level);

        if (level < 5 && PlayerUpgrades.components >= cost)
        {
            PlayerUpgrades.components -= cost;
            level++;

            UpdateSquares(squares, level);
            costText.text = "COST: " + GetCost(level);
            currencyText.text = "x " + PlayerUpgrades.components;
        }
    }

    int GetCost(int level)
    {
        return (int)Mathf.Pow(2, level) * 10;
    }

    void UpdateUI()
    {
        UpdateSquares(moveSquares, PlayerUpgrades.movementLevel);
        moveCostText.text = "COST: " + GetCost(PlayerUpgrades.movementLevel);

        UpdateSquares(shieldSquares, PlayerUpgrades.shieldLevel);
        shieldCostText.text = "COST: " + GetCost(PlayerUpgrades.shieldLevel);

        UpdateSquares(shootSquares, PlayerUpgrades.shootLevel);
        shootCostText.text = "COST: " + GetCost(PlayerUpgrades.shootLevel);

        UpdateSquares(cargoSquares, PlayerUpgrades.cargoLevel);
        shootCostText.text = "COST: " + GetCost(PlayerUpgrades.cargoLevel);
    }

    void UpdateSquares(Image[] squares, int level)
    {
        for (int i = 0; i < squares.Length; i++)
            squares[i].color = (i < level) ? Color.white : new Color(1, 1, 1, 0.2f);
    }

    void SaveAndReturn()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void ContinueGame()
    {
        SceneManager.LoadScene("GameScene");
    }
}
