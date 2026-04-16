using UnityEngine;

public class ShapeDatabaseRuntime : MonoBehaviour
{
    [SerializeField] ShapeDatabase _database;

    public static ShapeDatabaseRuntime Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public ShapeData GetRandomShape()
    {
        return _database.Shapes[Random.Range(0, _database.Shapes.Length)];
    }
}
