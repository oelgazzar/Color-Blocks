using System;
using UnityEngine;

public class PolyminoSpawner : MonoBehaviour
{
    [SerializeField] Transform[] _spawnPoints;
    [SerializeField] Polyomino _shapePrefab;

    float timer = 0;
    float _interval = 3f;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= _interval)
        {
            SpawnShape();
            timer = 0;
        }
    }

    private void SpawnShape()
    {
        var shape = Instantiate(_shapePrefab, _spawnPoints[0].position, Quaternion.identity);
        var shapeData = ShapeDatabaseRuntime.Instance.GetRandomShape();
        shape.Init(shapeData);
    }
}
