using System;
using System.Globalization;
using System.Linq;
using Firebase.RemoteConfig;
using UnityEngine;

// [ABTest] Early-game balance controlled by ONE Firebase Remote Config switch: "NewGameplay".
//
//   NewGameplay = true  (DEFAULT, also when the key is missing or the fetch fails)
//       -> new faster early game (preset values below).
//   NewGameplay = false
//       -> previous gameplay, exactly as before (ads fixes are in the code, so they apply to both groups).
//
// Optional fine-tuning (only used when NewGameplay = true): set any AB_* key in Firebase to override one
// preset value without a new build. They are ignored when NewGameplay = false.
public static class ABTestConfig
{
    public const string NewGameplayKey           = "NewGameplay";              // bool, default true
    public const string StartCarryCapacityKey    = "AB_StartCarryCapacity";    // optional override
    public const string HarvestTimeKey           = "AB_HarvestTime";           // optional override (seconds per cut)
    public const string CustomerMinItemsKey      = "AB_CustomerMinItems";      // optional override (1..3)
    public const string CustomerExtraItemChanceKey = "AB_CustomerExtraItemChance"; // optional override (0..1): chance a customer buys 1 extra item
    public const string DishPriceMultiplierKey   = "AB_DishPriceMultiplier";   // optional override
    public const string UnlockPriceMultiplierKey = "AB_UnlockPriceMultiplier"; // optional override (keep <= 1)
    public const string KitchenRefillEveryKey    = "AB_KitchenRefillEvery";    // optional override (0 = never stops)
    public const string NewUIKey                 = "newUI";                    // bool, default true: new UI look (own switch, independent of NewGameplay)
    public const string PowerUpsKey              = "powerUps";                 // bool, default true: floor power-ups / briefcase
    public const string DoubleRewardKey          = "2xReward";                 // bool, default true: 2X INCOME offer button
    public const string NewShopKey               = "newShop";                  // bool, default true: new shop page in the store
    public const string LowEconomyKey            = "newLowEconomy";            // bool, default true: C2C-style small numbers (all cash x1/3), new installs only
    public const string TwoXPlacementKey         = "placementTwoX";            // int 1..3, default 3: 2X button 1 = left, 2 = middle, 3 = right
    public const string RemoveAdPanelKey         = "removeAdPanel";            // int, default 4: show the Remove Ads panel after every N interstitials (0 = never)

    // ---- Previous gameplay (NewGameplay = false) ----
    private const int   OldStartCarryCapacity    = 2;
    private const float OldHarvestTime           = -1f;  // -1 = keep the scene value (2.25 s)
    private const int   OldCustomerMinItems      = 1;
    private const float OldCustomerExtraItemChance = 0f;
    private const float OldDishPriceMultiplier   = 1f;
    private const float OldUnlockPriceMultiplier = 1f;
    private const int   OldKitchenRefillEvery    = 20;

    // ---- New gameplay preset (NewGameplay = true) ----
    // Incremental idle-arcade feel: small start, upgrades still matter.
    private const int   NewStartCarryCapacity    = 3;    // was 2 (upgrades still add on top)
    private const float NewHarvestTime           = 1.0f; // was 2.25 s per cut
    private const int   NewCustomerMinItems      = 1;    // unchanged minimum
    private const float NewCustomerExtraItemChance = 0.25f; // 1 in 4 customers buys one extra item, once 2+ shelves exist
    private const float NewCustomerSpawnDelayX    = 0.8f;  // customers arrive 25% more often (spawn delay x0.8)
    private const float OldCustomerSpawnDelayX    = 1f;
    public const string CustomerSpawnDelayKey     = "AB_CustomerSpawnDelayX"; // optional override (0.3..2)
    private const float NewDishPriceMultiplier   = 1f;   // unchanged
    private const float NewUnlockPriceMultiplier = 1f;   // unchanged
    private const int   NewKitchenRefillEvery    = 20;   // unchanged: kitchen "Add Item" stop kept (kitchen upgrades stay useful)

    // Defaults = NEW gameplay (used until/unless Remote Config says NewGameplay = false)
    public static bool  NewGameplay           = true;
    public static int   StartCarryCapacity    = NewStartCarryCapacity;
    public static float HarvestTime           = NewHarvestTime;
    public static int   CustomerMinItems      = NewCustomerMinItems;
    public static float CustomerExtraItemChance = NewCustomerExtraItemChance;
    public static float CustomerSpawnDelayMultiplier = NewCustomerSpawnDelayX;
    public static float DishPriceMultiplier   = NewDishPriceMultiplier;
    public static float UnlockPriceMultiplier = NewUnlockPriceMultiplier;
    public static int   KitchenRefillEvery    = NewKitchenRefillEvery;
    public static bool  NewUI                 = true; // [NewUI] restyled panels/buttons; false = original look
    public static int   RemoveAdPanelEvery    = 4;
    public const string CustomerCountKey         = "customerCount";            // int 3..5, default 5: customers in the store at the start (NewGameplay)
    public static int   CustomerCount         = 5;

    // ---- [CameraTest] RC "cameraPreset": 1 = current camera (default), 2 = Crop to Craft style, 3 = Township style.
    // Locked per install the first time the game camera starts: new installs get the RC value, players who
    // already have progress keep the current camera, and nobody's camera changes between sessions.
    public const string CameraPresetKey = "cameraPreset";
    const string CameraPresetPref = "NF_CameraPreset";
    static int _rcCameraPreset = 1;
    static int _cameraPreset = -1;   // -1 = not decided yet

    public static int CameraPreset
    {
        get
        {
            if (_cameraPreset < 0)
            {
                if (PlayerPrefs.HasKey(CameraPresetPref)) _cameraPreset = Mathf.Clamp(PlayerPrefs.GetInt(CameraPresetPref), 1, 3);
                else
                {
                    bool freshInstall = PlayerPrefs.GetFloat("GameTime", 0f) < 30f;
                    _cameraPreset = freshInstall ? _rcCameraPreset : 1;
                    PlayerPrefs.SetInt(CameraPresetPref, _cameraPreset);
                    PlayerPrefs.Save();
                    Debug.Log("[ABTest] camera locked: preset=" + _cameraPreset + " (fresh install=" + freshInstall + ")");
                }
            }
            return _cameraPreset;
        }
    }
    public static bool  PowerUpsEnabled       = true;  // [RC] powerUps
    public static bool  DoubleRewardEnabled   = true;  // [RC] 2xReward
    public static bool  NewShop               = true;  // [RC] newShop
    public static int   TwoXPlacement         = 3;     // [RC] placementTwoX

    // ---- [Economy] "newLowEconomy": Crop to Craft / Pizza Ready style small numbers, tuned with two scales:
    //   income (what a sold dish pays)    RC "lowEconomyIncome", default 0.34  -> burger 15 -> 5
    //   costs  (unlocks, upgrades, hires,  RC "lowEconomyCost",   default 0.5   -> popcorn machine 300 -> 150
    //           rewards, packs, start cash)
    // Costs fall less than income, so the start is no longer too rich (one item ~ $5, 2nd machine ~ $150, like C2C).
    // The choice is locked per install the first time it is needed: players who already have progress keep
    // the economy they started with, so their cash / saved prices never mix two scales.
    public const string LowEconomyIncomeKey = "lowEconomyIncome";
    public const string LowEconomyCostKey   = "lowEconomyCost";
    public static float LowIncomeScale = .34f;
    public static float LowCostScale   = .5f;
    const string LowEconomyPref = "NF_LowEconomy";
    static int _lowEconomy = -1;   // -1 = not decided yet
    static bool _rcLowEconomy = true;

    public static bool LowEconomy
    {
        get
        {
            if (_lowEconomy < 0)
            {
                if (PlayerPrefs.HasKey(LowEconomyPref)) _lowEconomy = PlayerPrefs.GetInt(LowEconomyPref);
                else
                {
                    bool freshInstall = PlayerPrefs.GetFloat("GameTime", 0f) < 30f;
                    _lowEconomy = freshInstall && _rcLowEconomy ? 1 : 0;
                    PlayerPrefs.SetInt(LowEconomyPref, _lowEconomy);
                    PlayerPrefs.Save();
                    Debug.Log("[ABTest] economy locked: low=" + (_lowEconomy == 1) + " (fresh install=" + freshInstall + ")");
                }
            }
            return _lowEconomy == 1;
        }
    }

    // [Mart2] new installs (with NewGameplay) open mart 2 after 75% of mart 1 is unlocked; older players keep
    // the previous play-time rule so nobody loses access to a mart they already have
    public static bool Mart2NeedsProgress
    {
        get
        {
            if (!NewGameplay) return false;
            if (!PlayerPrefs.HasKey("NF_NewInstall"))
                PlayerPrefs.SetInt("NF_NewInstall", PlayerPrefs.GetFloat("GameTime", 0f) < 30f ? 1 : 0);
            return PlayerPrefs.GetInt("NF_NewInstall") == 1;
        }
    }

    // active cost scale (1 = previous economy); saved with unlock progress so a change can be converted
    public static float CostScale => LowEconomy ? LowCostScale : 1f;

    // any cost or reward (unlock, upgrade, hire, gift, pack): small values stay whole, bigger ones end in 0 / 5
    public static float Price(float v)
    {
        if (!LowEconomy || v <= 0) return v;
        return Nice(v * LowCostScale);
    }
    public static int Price(int v) { return Mathf.RoundToInt(Price((float)v)); }

    // what a sold dish pays (and "Earn N cash" targets, which are reached by selling)
    public static float Income(float v)
    {
        if (!LowEconomy || v <= 0) return v;
        return Nice(v * LowIncomeScale);
    }

    static float Nice(float x)
    {
        if (x < 20f) return Mathf.Max(1f, Mathf.Round(x));
        return Mathf.Round(x / 5f) * 5f;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Subscribe()
    {
        RemoteConfigManager.FirebaseRemoteConfigLoadedEvent -= OnRemoteConfigLoaded;
        RemoteConfigManager.FirebaseRemoteConfigLoadedEvent += OnRemoteConfigLoaded;
    }

    private static void OnRemoteConfigLoaded(FirebaseRemoteConfig rc)
    {
        if (rc == null) { var _ = LowEconomy; return; } // fetch failed -> keep defaults (new gameplay), lock economy
        try
        {
            ApplyPreset(ReadBool(rc, NewGameplayKey, true)); // key missing -> new gameplay
            NewUI = ReadBool(rc, NewUIKey, ReadBool(rc, "NewUI", true)); // key missing -> new UI
            RemoveAdPanelEvery = Mathf.Max(0, ReadInt(rc, RemoveAdPanelKey, 4));
            CustomerCount = Mathf.Clamp(ReadInt(rc, CustomerCountKey, 5), 3, 5);
            _rcCameraPreset = Mathf.Clamp(ReadInt(rc, CameraPresetKey, 1), 1, 3);
            PowerUpsEnabled = ReadBool(rc, PowerUpsKey, true);
            DoubleRewardEnabled = ReadBool(rc, DoubleRewardKey, true);
            NewShop = ReadBool(rc, NewShopKey, true);
            TwoXPlacement = Mathf.Clamp(ReadInt(rc, TwoXPlacementKey, 3), 1, 3);
            _rcLowEconomy = ReadBool(rc, LowEconomyKey, true);
            LowIncomeScale = Mathf.Clamp(ReadFloat(rc, LowEconomyIncomeKey, LowIncomeScale), .05f, 1f);
            LowCostScale = Mathf.Clamp(ReadFloat(rc, LowEconomyCostKey, LowCostScale), .05f, 1f);
            var low = LowEconomy; // locks it for this install if not decided yet

            if (NewGameplay)
            {
                StartCarryCapacity    = Mathf.Clamp(ReadInt(rc, StartCarryCapacityKey, StartCarryCapacity), 1, 50);
                HarvestTime           = ReadFloat(rc, HarvestTimeKey, HarvestTime);
                CustomerMinItems      = Mathf.Clamp(ReadInt(rc, CustomerMinItemsKey, CustomerMinItems), 1, 3);
                CustomerExtraItemChance = Mathf.Clamp01(ReadFloat(rc, CustomerExtraItemChanceKey, CustomerExtraItemChance));
                CustomerSpawnDelayMultiplier = Mathf.Clamp(ReadFloat(rc, CustomerSpawnDelayKey, CustomerSpawnDelayMultiplier), .3f, 2f);
                DishPriceMultiplier   = Mathf.Clamp(ReadFloat(rc, DishPriceMultiplierKey, DishPriceMultiplier), 0.1f, 10f);
                UnlockPriceMultiplier = Mathf.Clamp(ReadFloat(rc, UnlockPriceMultiplierKey, UnlockPriceMultiplier), 0.1f, 10f);
                KitchenRefillEvery    = Mathf.Max(0, ReadInt(rc, KitchenRefillEveryKey, KitchenRefillEvery));
            }

            Debug.Log($"[ABTest] NewGameplay={NewGameplay} capacity={StartCarryCapacity} harvestTime={HarvestTime} " +
                      $"customerMinItems={CustomerMinItems} extraItemChance={CustomerExtraItemChance} dishPriceX={DishPriceMultiplier} unlockPriceX={UnlockPriceMultiplier} " +
                      $"kitchenRefillEvery={KitchenRefillEvery} newUI={NewUI} removeAdPanel={RemoveAdPanelEvery} powerUps={PowerUpsEnabled} 2xReward={DoubleRewardEnabled} newShop={NewShop} placementTwoX={TwoXPlacement} lowEconomy={LowEconomy} income={LowIncomeScale} cost={LowCostScale}");
        }
        catch (Exception e)
        {
            ApplyPreset(true);
            Debug.LogError("[ABTest] Could not read Remote Config values, using new gameplay (default): " + e.Message);
        }
    }

    public static void ApplyPreset(bool newGameplay)
    {
        NewGameplay           = newGameplay;
        StartCarryCapacity    = newGameplay ? NewStartCarryCapacity    : OldStartCarryCapacity;
        HarvestTime           = newGameplay ? NewHarvestTime           : OldHarvestTime;
        CustomerMinItems      = newGameplay ? NewCustomerMinItems      : OldCustomerMinItems;
        CustomerExtraItemChance = newGameplay ? NewCustomerExtraItemChance : OldCustomerExtraItemChance;
        CustomerSpawnDelayMultiplier = newGameplay ? NewCustomerSpawnDelayX : OldCustomerSpawnDelayX;
        DishPriceMultiplier   = newGameplay ? NewDishPriceMultiplier   : OldDishPriceMultiplier;
        UnlockPriceMultiplier = newGameplay ? NewUnlockPriceMultiplier : OldUnlockPriceMultiplier;
        KitchenRefillEvery    = newGameplay ? NewKitchenRefillEvery    : OldKitchenRefillEvery;
    }

    private static bool ReadBool(FirebaseRemoteConfig rc, string key, bool fallback)
    {
        if (!rc.Keys.Contains(key)) return fallback;
        var s = rc.GetValue(key).StringValue;
        return bool.TryParse(s, out var v) ? v : (s == "1" ? true : (s == "0" ? false : fallback));
    }

    private static int ReadInt(FirebaseRemoteConfig rc, string key, int fallback)
    {
        if (!rc.Keys.Contains(key)) return fallback;
        var s = rc.GetValue(key).StringValue;
        return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) ? v : fallback;
    }

    private static float ReadFloat(FirebaseRemoteConfig rc, string key, float fallback)
    {
        if (!rc.Keys.Contains(key)) return fallback;
        var s = rc.GetValue(key).StringValue;
        return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : fallback;
    }
}
