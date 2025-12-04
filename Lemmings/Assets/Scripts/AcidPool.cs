using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AcidPool : MonoBehaviour
{
    [SerializeField]
    private GameObject _acidDropPrefab;
    [SerializeField]
    private Transform _acidDropParent;
    [SerializeField]
    private List<Transform> _spawnPoints = new List<Transform>();
    [SerializeField]
    private float _minWaveWait = 0.2f;
    [SerializeField]
    private float _minDropWait = 0.2f;

    private Coroutine _dripRoutine;

    private void Start()
    {
        StartDripRoutine();
    }
    public void StartDripRoutine()
    {
        StopDripRoutine();
        StartCoroutine(DripRoutine());

    }

    IEnumerator DripRoutine()
    {
        while (true)
        {
            List<Transform> unusedSpawnPoints = _spawnPoints.ToList();
            int DropAmount = Random.Range(1, _spawnPoints.Count + 1);
            for (int i = 0; i < DropAmount; i++)
            {
                int index = Random.Range(0, unusedSpawnPoints.Count);
                Transform target = unusedSpawnPoints[index];
                SpawnDrop(target);
                unusedSpawnPoints.Remove(target);

                float waitDrop = _minDropWait + Random.Range(0f, 0.2f);
                yield return new WaitForSeconds(waitDrop);
            }
            float waitWave = _minWaveWait + Random.Range(0f, 0.5f);
            yield return new WaitForSeconds(waitWave);
        }
    }
    private void SpawnDrop(Transform spawnPoint)
    {
        Instantiate(_acidDropPrefab, spawnPoint.position, Quaternion.identity, _acidDropParent);
    }

    public void StopDripRoutine()
    {
        if (_dripRoutine != null)
        {
            StopCoroutine(_dripRoutine);
        }
        _dripRoutine = null;
    }
}
