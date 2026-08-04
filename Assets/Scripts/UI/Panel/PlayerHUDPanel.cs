using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 游戏内 HUD 面板
/// 数据通过 GameUIContext 注入，运行时通过事件更新
/// </summary>
public class PlayerHUDPanel : BasePanel
{
    [Header("血条")]
    public Image imgHp;

    [Header("经验条")]
    public Image imgExp;
    public Text txtLevel;

    [Header("波次与击杀")]
    public Text txtWave;
    public Text txtKillCount;

    [Header("武器槽位")]
    public Image[] weaponIcons = new Image[4];
    public Text[] weaponLevelTexts = new Text[4];

    [Header("属性面板")]
    public GameObject attributePanel;
    public Text txtArmor;
    public Text txtSpeed;
    public Text txtDamageBonus;
    public Text txtAttackRange;
    public Text txtPickupRange;

    private float maxHpBarWidth;
    private WaveManager sessionState;
    private WeaponManager weaponLoadout;
    private PlayerLevel playerProgress;
    private PlayerStats playerStats;

    public override void BindContext(GameUIContext context)
    {
        sessionState = context.SessionState;
        weaponLoadout = context.WeaponLoadout;
        playerProgress = context.PlayerProgress;
        playerStats = context.PlayerStats;
    }

    public override void Init()
    {
        maxHpBarWidth = imgHp.rectTransform.sizeDelta.x;

        playerStats.HpChanged += OnHpChanged;
        playerProgress.ExpChanged += OnExpChanged;
        playerProgress.LevelUp += OnLevelUp;
        sessionState.WaveStarted += OnWaveStart;
        EventCenter.AddListener(GameEvents.EnemyDied, OnEnemyDied);
        if (weaponLoadout != null)
            weaponLoadout.Changed += RefreshWeaponSlots;
    }

    protected override void OnShow()
    {
        if (sessionState == null ||
            weaponLoadout == null ||
            playerProgress == null ||
            playerStats == null)
        {
            Debug.LogError("[PlayerHUDPanel] Missing GameUIContext.", this);
            return;
        }

        int wave = Mathf.Max(1, sessionState.CurrentWave);
        int totalWaves = sessionState.TotalWaves;
        int kills = sessionState.TotalKills;

        txtLevel.text = $"Lv.{playerProgress.Level}";
        txtWave.text = $"波次 {wave} / {totalWaves}";
        txtKillCount.text = $"击杀 {kills}";

        OnHpChanged(playerStats.CurrentHp);
        OnExpChanged(
            playerProgress.CurrentExp,
            playerProgress.ExpToNextLevel);

        attributePanel.SetActive(false);

        RefreshWeaponSlots();
        RefreshAttributes();
    }

    protected override void OnHide()
    {
        if (playerStats != null)
            playerStats.HpChanged -= OnHpChanged;
        if (playerProgress != null)
        {
            playerProgress.ExpChanged -= OnExpChanged;
            playerProgress.LevelUp -= OnLevelUp;
        }
        if (sessionState != null)
            sessionState.WaveStarted -= OnWaveStart;
        EventCenter.RemoveListener(GameEvents.EnemyDied, OnEnemyDied);
        if (weaponLoadout != null)
            weaponLoadout.Changed -= RefreshWeaponSlots;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Navigation.ShowPanel<PauseMenuPanel>();
        }

        if (!Navigation.IsPanelVisible<PauseMenuPanel>() &&
            Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleAttributePanel();
        }
    }

    private void OnHpChanged(int currentHp)
    {
        float hpRatio = Mathf.Clamp01((float)currentHp / playerStats.MaxHp);
        imgHp.rectTransform.sizeDelta = new Vector2(
            maxHpBarWidth * hpRatio,
            imgHp.rectTransform.sizeDelta.y);
    }

    private void OnExpChanged(int currentExp, int expToNext)
    {
        imgExp.rectTransform.sizeDelta = new Vector2(expToNext > 0 ? (float)currentExp / expToNext * 1500f : 1500f, imgExp.rectTransform.sizeDelta.y);
    }

    private void OnLevelUp(int newLevel)
    {
        txtLevel.text = $"Lv.{newLevel}";
        RefreshAttributes();
    }

    private void OnWaveStart(int wave)
    {
        txtWave.text = $"波次 {wave} / {sessionState.TotalWaves}";
    }

    private void OnEnemyDied()
    {
        txtKillCount.text = $"击杀 {sessionState.TotalKills}";
    }

    public void RefreshWeaponSlots()
    {
        if (weaponLoadout == null)
            return;

        System.Collections.Generic.IReadOnlyList<WeaponSlot> slots = weaponLoadout.Slots;

        for (int i = 0; i < 4; i++)
        {
            bool hasWeapon = i < slots.Count
                          && slots[i] != null
                          && slots[i].weaponData != null;

            if (weaponIcons[i] != null)
            {
                weaponIcons[i].enabled = hasWeapon;
                if (hasWeapon)
                    weaponIcons[i].sprite = slots[i].weaponData.icon;
            }

            if (weaponLevelTexts[i] != null)
            {
                weaponLevelTexts[i].text = hasWeapon ? $"Lv.{slots[i].level}" : "";
            }
        }
    }

    public void RefreshAttributes()
    {
        txtArmor.text = $"护甲: {playerStats.TotalArmor}";
        txtSpeed.text = $"移速: {playerStats.TotalSpeed:F1}";
        float damageBonusPercent = (playerStats.TotalDamageBonus - 1f) * 100f;
        txtDamageBonus.text = $"伤害加成: +{damageBonusPercent:F0}%";
        txtAttackRange.text = $"攻击范围: {playerStats.AttackRangeMulti:F1}";
        txtPickupRange.text = $"拾取范围: {playerStats.TotalPickupRange:F1}";
    }

    public void ToggleAttributePanel()
    {
        if (attributePanel != null)
        {
            attributePanel.SetActive(!attributePanel.activeSelf);
            if (attributePanel.activeSelf)
                RefreshAttributes();
        }
    }

    private void OnDestroy()
    {
        OnHide();
    }
}
