using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 游戏内 HUD 面板
/// 初始化时连接本局数据，运行时通过事件更新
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

    public override void Init()
    {
        maxHpBarWidth = imgHp.rectTransform.sizeDelta.x;

        PlayerStats.Instance.HpChanged += OnHpChanged;
        PlayerLevel.Instance.ExpChanged += OnExpChanged;
        PlayerLevel.Instance.LevelUp += OnLevelUp;
        WaveManager.Instance.WaveStarted += OnWaveStart;
        EventCenter.AddListener(GameEvents.EnemyDied, OnEnemyDied);
        WeaponManager.Instance.Changed += RefreshWeaponSlots;
    }

    protected override void OnOpen()
    {
        int wave = Mathf.Max(1, WaveManager.Instance.CurrentWave);

        txtLevel.text = $"Lv.{PlayerLevel.Instance.Level}";
        txtWave.text = $"波次 {wave} / {WaveManager.Instance.TotalWaves}";
        txtKillCount.text = $"击杀 {WaveManager.Instance.TotalKills}";

        OnHpChanged(PlayerStats.Instance.CurrentHp);
        OnExpChanged(PlayerLevel.Instance.CurrentExp, PlayerLevel.Instance.ExpToNextLevel);

        attributePanel.SetActive(false);

        RefreshWeaponSlots();
        RefreshAttributes();
    }

    protected override void OnClose()
    {
        PlayerStats.Instance.HpChanged -= OnHpChanged;
        PlayerLevel.Instance.ExpChanged -= OnExpChanged;
        PlayerLevel.Instance.LevelUp -= OnLevelUp;
        if (WaveManager.Instance != null)
            WaveManager.Instance.WaveStarted -= OnWaveStart;

        EventCenter.RemoveListener(GameEvents.EnemyDied, OnEnemyDied);

        if (WeaponManager.Instance != null)
            WeaponManager.Instance.Changed -= RefreshWeaponSlots;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager.Instance.ShowPanel<PausePanel>();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleAttributePanel();
        }
    }

    private void OnHpChanged(int currentHp)
    {
        float hpRatio = Mathf.Clamp01((float)currentHp / PlayerStats.Instance.MaxHp);
        imgHp.rectTransform.sizeDelta = new Vector2(maxHpBarWidth * hpRatio, imgHp.rectTransform.sizeDelta.y);
    }

    private void OnExpChanged(int currentExp, int expToNext)
    {
        imgExp.rectTransform.sizeDelta =
            new Vector2(expToNext > 0 ? (float)currentExp / expToNext * 1500f : 1500f, imgExp.rectTransform.sizeDelta.y);
    }

    private void OnLevelUp(int newLevel)
    {
        txtLevel.text = $"Lv.{newLevel}";
        RefreshAttributes();
    }

    private void OnWaveStart(int wave)
    {
        txtWave.text = $"波次 {wave} / {WaveManager.Instance.TotalWaves}";
    }

    private void OnEnemyDied()
    {
        txtKillCount.text = $"击杀 {WaveManager.Instance.TotalKills}";
    }

    public void RefreshWeaponSlots()
    {
        System.Collections.Generic.IReadOnlyList<WeaponSlot> slots = WeaponManager.Instance.Slots;

        for (int i = 0; i < 4; i++)
        {
            bool hasWeapon = i < slots.Count && slots[i] != null && slots[i].weaponData != null;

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
        txtArmor.text = $"护甲: {PlayerStats.Instance.TotalArmor}";
        txtSpeed.text = $"移速: {PlayerStats.Instance.TotalSpeed:F1}";
        float damageBonusPercent = (PlayerStats.Instance.TotalDamageBonus - 1f) * 100f;
        txtDamageBonus.text = $"伤害加成: +{damageBonusPercent:F0}%";
        txtAttackRange.text = $"攻击范围: {PlayerStats.Instance.AttackRangeMulti:F1}";
        txtPickupRange.text = $"拾取范围: {PlayerStats.Instance.TotalPickupRange:F1}";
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
}
