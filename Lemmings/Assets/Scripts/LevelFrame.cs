using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LevelFrame : MonoBehaviour
{
    [SerializeField]
    private Transform _mainCamera;
    [SerializeField]
    private RectTransform _leftPoint;
    [SerializeField]
    private RectTransform _rightPoint;
    [SerializeField]
    private float _scrollSpeed;

    private bool _isInteractable = false;
    private Coroutine _showLevelScoperoutine;


    private void ScrollLeft(float speed)
    {
        if (_mainCamera.position.x > _leftPoint.position.x)
        {
            _mainCamera.Translate(Vector3.left * speed);
        }
    }
    private void ScrollRight(float speed)
    {
        if (_mainCamera.position.x < _rightPoint.position.x)
        {
            _mainCamera.Translate(Vector3.right * speed);
        }
    }
    public void SetScrollInput(bool left, bool right)
    {
        if (!_isInteractable) { return; }

        if (left)
        {
            if (right)
            {
                return;
            }
            else
            {
                ScrollLeft(_scrollSpeed);
            }
        }
        else if (right)
        {
            ScrollRight(_scrollSpeed);
        }
    }

    IEnumerator ShowLevelScope()
    {
        _isInteractable = false;
        _mainCamera.position = _rightPoint.position;
        yield return new WaitForSeconds(2f);
        while (_mainCamera.position.x > _leftPoint.position.x)
        {
            ScrollLeft(_scrollSpeed / 2);
            yield return new WaitForEndOfFrame();
        }
        GameManager.Instance.CurrentLevel.StartLevel();
        _isInteractable = true;
    }
    public void StartShowLevelScope()
    {
        _showLevelScoperoutine = StartCoroutine(ShowLevelScope());

    }

    private void OnDestroy()
    {
        if (_showLevelScoperoutine != null)
        {
            StopCoroutine(_showLevelScoperoutine);
        }
        _showLevelScoperoutine = null;
    }
    [ContextMenu("SetCameraLeft")]
    public void SetCameraLeft()
    {
        _mainCamera.position = _leftPoint.position;
    }
    [ContextMenu("SetCameraRight")]
    public void SetCameraRight()
    {
        _mainCamera.position = _rightPoint.position;
    }
}
