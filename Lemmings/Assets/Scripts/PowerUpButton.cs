using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpButton : MonoBehaviour
{
    [SerializeField]
    private Sprite _defaultSprite;
    [SerializeField]
    private Sprite _selectedSprite;
    [SerializeField]
    private Image _buttonImage;
    [SerializeField]
    private Image _icon;
    [SerializeField]
    private TextMeshProUGUI _chargesText;
    [SerializeField]
    private PowerUp _powerUp;
    [SerializeField]
    private string _powerUpName;
    [SerializeField]
    private string _powerUpDescription;

    private int _charges;

    public void InitializeButton(int charges, Sprite iconSprite)
    {
        _charges = charges;
        _chargesText.text = _charges >= 0 ? _charges.ToString() : "";
        _icon.sprite = iconSprite;
        PowerUpManager.ButtonSelected += DisplaySelected;
    }

    public void OnClick()
    {
        PowerUpManager powerUpManager = GameManager.Instance.CurrentLevel.PowerUpManager;
        if (!powerUpManager.IsInteractable) { return; }

        if (powerUpManager.SelectedPowerUpButtom == this)
        {
            powerUpManager.SelectPowerUp(null);
        }
        else
        {
            powerUpManager.SelectPowerUp(this);
        }
    }
    public void DisplaySelected(PowerUpButton powerUpButton)
    {
        _buttonImage.sprite = powerUpButton == this ? _selectedSprite : _defaultSprite;
    }
    public void UseCharge()
    {
        _charges--;
        _chargesText.text = _charges >= 0 ? _charges.ToString() : "";
        if (_charges == 0)
        {
            GameManager.Instance.CurrentLevel.PowerUpManager.SelectPowerUp(null);
        }
    }
    public PowerUp GetPowerUp()
    {
        return _powerUp;
    }
    public string GetPowerUpText()
    {
        return $"{_powerUpName}: {_powerUpDescription}";
    }
    public Sprite GetIcon()
    {
        return _icon.sprite;
    }

    private void OnDestroy()
    {
        PowerUpManager.ButtonSelected -= DisplaySelected;
    }

}
