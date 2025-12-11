using UnityEngine;

public static class PlayerUpgrades
{
    // Movement Speed level (0–5)
    public static int movementLevel = 0;

    // Shield cooldown reduction (0–5)
    public static int shieldLevel = 0;

    // Shooting cooldown reduction (0–5)
    public static int shootLevel = 0;

    // Increase cargo capacity(0-5)
    public static int cargoLevel = 0;

    // Currency (components collected)
    public static int components = 100;

    public static void ResetUpgrades()
    {
        movementLevel = 0;
        shieldLevel = 0;
        shootLevel = 0;
        cargoLevel = 0;
        components = 0;
    }
}
