using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpManager : MonoBehaviour
{
    public PowerUpButton SelectedPowerUpButtom { get; private set; }
    public PowerUp SelectedPowerUp { get; private set; }
    private Dictionary<PowerUp, int> _powerUpSet = new Dictionary<PowerUp, int>();

    [SerializeField]
    private GameObject _toolbar;
    [SerializeField]
    private Image _previewIcon;
    [SerializeField]
    private TextMeshProUGUI _previewText;
    [SerializeField]
    private PowerUpButton _guardButton;
    [SerializeField]
    private PowerUpButton _umbrellaButton;
    [SerializeField]
    private PowerUpButton _climbButton;
    [SerializeField]
    private PowerUpButton _acidShieldButton;
    [SerializeField]
    private PowerUpButton _deathButton;

    public bool IsInteractable = false;

    public delegate void PowerUpButtonSelectedHandler(PowerUpButton powerUpButton);
    public static event PowerUpButtonSelectedHandler ButtonSelected;

    private void Start()
    {
        SetUpPowerUpSet(GameManager.Instance.GetCurrentDataSet().PowerUpSet);
        UpdatePreview();
    }
    public void ToggleToolbar(bool enabled)
    {
        _toolbar.SetActive(enabled);
        IsInteractable = true;
    }
    public void SetUpPowerUpSet(PowerUpSet powerUpSet)
    {
        _powerUpSet.Add(PowerUp.Guard, powerUpSet.GuardNumber);
        _powerUpSet.Add(PowerUp.Umbrella, powerUpSet.UmbrellaNumber);
        _powerUpSet.Add(PowerUp.Climb, powerUpSet.ClimbNumber);
        _powerUpSet.Add(PowerUp.AcidShield, powerUpSet.AcidShieldNumber);

        InitializeButtons();
    }
    private void InitializeButtons()
    {
        GameSettings gameSettings = GameManager.Instance.GameSettings;
        _guardButton.InitializeButton(_powerUpSet[PowerUp.Guard], gameSettings.GuardIcon);
        _umbrellaButton.InitializeButton(_powerUpSet[PowerUp.Umbrella], gameSettings.UmbrellaIcon);
        _climbButton.InitializeButton(_powerUpSet[PowerUp.Climb], gameSettings.ClimbIcon);
        _acidShieldButton.InitializeButton(_powerUpSet[PowerUp.AcidShield], gameSettings.AcidShieldIcon);
        _deathButton.InitializeButton(-1, gameSettings.DeathIcon);
    }
    public void SelectPowerUp(PowerUpButton powerUpButton)
    {
        SelectedPowerUpButtom = powerUpButton;
        SelectedPowerUp = SelectedPowerUpButtom != null ? SelectedPowerUpButtom.GetPowerUp() : PowerUp.None;
        ButtonSelected(SelectedPowerUpButtom);
        UpdatePreview();
    }
    public void UpdatePreview()
    {
        if (SelectedPowerUpButtom != null)
        {
            SetPreview(SelectedPowerUpButtom.GetIcon(), SelectedPowerUpButtom.GetPowerUpText());
        }
        else
        {
            SetPreview(GameManager.Instance.GameSettings.QuestionmarkIcon, "No PowerUp Selected");
        }
    }
    public void SetPreview(Sprite icon, string text)
    {
        _previewIcon.sprite = icon;
        _previewText.text = text;
    }

    public void GivePowerUpToLemming(Lemming lemming)
    {
        if (SelectedPowerUp == PowerUp.None) { return; }
        if (SelectedPowerUpButtom == null) { return; }

        if (lemming.GivePowerUp(SelectedPowerUp))
        {
            SelectedPowerUpButtom.UseCharge();
        }
    }
    public void KillAll()
    {
        GameManager.Instance.CurrentLevel.KillAll();
    }

}
