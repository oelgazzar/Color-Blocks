using System;
using UnityEngine;

[CreateAssetMenu(fileName = "ShapeDatabase", menuName = "Scriptable Objects/ShapeDatabase")]
public class ShapeDatabase : ScriptableObject
{
    public ShapeData[] Shapes;
}

[Serializable]
public class ShapeData
{
    public string ShapeId;
    public Vector2Int[] BlockData;
}
