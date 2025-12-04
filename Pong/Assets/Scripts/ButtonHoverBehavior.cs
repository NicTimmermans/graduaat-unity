using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonHoverBehavior : MonoBehaviour
{
    [SerializeField]
    private Button _button;
    [SerializeField]
    private Sprite _defaultSprite;
    [SerializeField]
    private Sprite _hoverSprite;
    [SerializeField]
    private TextMeshProUGUI _buttonText;
    [SerializeField]
    private Color32 _defaultColor;
    [SerializeField]
    private Color32 _hoverColor;

    private void OnEnable()
    {
        _button.image.sprite = _defaultSprite;
        _buttonText.color = _defaultColor;
    }

    public void ChangeButtonSprite(bool isHovering)
    {
        _button.image.sprite = isHovering ? _hoverSprite : _defaultSprite;
    }
    public void ChangeTextColor(bool isHovering)
    {
        _buttonText.color = isHovering ? _hoverColor : _defaultColor;
    }
}
