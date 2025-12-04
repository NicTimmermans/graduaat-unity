using System.Collections;
using UnityEngine;

public class LemmingSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _LemmingPrefab;
    [SerializeField]
    private Transform _spawnPoint;

    public bool IsSpawning { get; private set; } = false;

    private Coroutine _spawnCoroutine;

    public void StartSpawning()
    {
        _spawnCoroutine = StartCoroutine(SpawnLemmings());
    }

    IEnumerator SpawnLemmings()
    {
        StopSpawning();
        IsSpawning = true;
        float spawnRate = GameManager.Instance.GetCurrentDataSet().SpawnRate;
        for (int i = 0; i < GameManager.Instance.CurrentLevelData.SpawnAmount; i++)
        {
            GameObject spawn = Instantiate(_LemmingPrefab, _spawnPoint.position, Quaternion.identity, GameManager.Instance.CurrentLevel.LemmingContainer);
            Lemming lemming = spawn.GetComponent<Lemming>();
            if (lemming != null)
            {
                GameManager.Instance.CurrentLevel.PushNewLemming(lemming);
            }
            else
            {
                Debug.LogError("Spawned object does not contain a Lemming component");
            }
            yield return new WaitForSeconds(spawnRate);
        }
        IsSpawning = false;
        GameManager.Instance.CurrentLevel.CheckLevelComplete();
    }

    public void StopSpawning()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
            IsSpawning = false;
            _spawnCoroutine = null;
        }
    }

}
