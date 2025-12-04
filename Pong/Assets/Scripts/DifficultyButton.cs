using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    private Button _button;

    [SerializeField]
    private Difficulty _difficulty;

    private void Awake()
    {
        _button = GetComponent<Button>();
        if (_button != null)
        {
            _button.onClick.AddListener(ChooseDifficulty);
        }
    }

    private void ChooseDifficulty()
    {
        UIManager.Instance.DifficultyButtonClick(_difficulty);
    }
    private void OnDestroy()
    {
        if (_button != null)
        {
            _button.onClick.RemoveListener(ChooseDifficulty);
        }
    }

}
