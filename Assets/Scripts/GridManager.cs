using System;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] Grid _grid;
    [SerializeField] int _gridSize;

    public static GridManager Instance { get; private set; }

    Block[,] _blocks;

    private void Awake()
    {
        Instance = this;

        _blocks = new Block[_gridSize, _gridSize];
    }

    public bool TrySnap(List<Block> blocks, out Vector2 offsetFromCenter)
    {
        offsetFromCenter = Vector2.zero;

        foreach (var block in blocks)
        {
            var cellPos = _grid.WorldToCell(block.transform.position);
            var cellCenter = _grid.GetCellCenterWorld(cellPos);
            offsetFromCenter = cellCenter - block.transform.position;
            if ( IsWithinGridBounds(cellPos) == false || IsEmptyCell(cellPos) == false)
            {
                return false;
            }
        }
        return true;
    }

    private bool IsEmptyCell(Vector3Int cellPos)
    {
        return _blocks[cellPos.x, cellPos.y] == null;
    }

    private bool IsWithinGridBounds(Vector3Int cellPos)
    {
        if (cellPos.x < 0 || cellPos.y < 0 || cellPos.x >= _gridSize || cellPos.y >= _gridSize)
            return false;

        return true;
    }

    public void LockPiece(List<Block> blocks)
    {
        foreach (var block in blocks)
        {
            var cellPos = _grid.WorldToCell(block.transform.position);
            var cellCenter = _grid.GetCellCenterWorld(cellPos);
            block.transform.position = cellCenter;
            _blocks[cellPos.x, cellPos.y] = block;
            block.transform.SetParent(null);
        }

        ClearRowsAndColumns();
    }

    private void ClearRowsAndColumns()
    {
        for (var y = 0; y < _gridSize; y++)
        {
            if (IsFullRow(y)) ClearRow(y);
        }

        for (var x = 0; x < _gridSize; x++)
        {
            if (IsFullColumn(x)) ClearColumn(x);
        }
    }

    private bool IsFullRow(int y)
    {
        int occupiedCells = 0;
        for (var x = 0; x < _gridSize; x++)
        {
            if (_blocks[x, y] != null) occupiedCells++;
        }

        return occupiedCells == _gridSize;
    }

    private bool IsFullColumn(int x)
    {
        int occupiedCells = 0;
        for (var y = 0; y < _gridSize; y++)
        {
            if (_blocks[x, y] != null) occupiedCells++;
        }

        return occupiedCells == _gridSize;
    }

    void ClearRow(int y)
    {
        for (var x = 0; x < _gridSize; x++)
        {
            var block = _blocks[x, y];
            Destroy(block.gameObject);
            _blocks[x, y] = null;
        }
    }

    void ClearColumn(int x)
    {
        for (var y = 0; y < _gridSize; y++)
        {
            var block = _blocks[x, y];
            Destroy(block.gameObject);
            _blocks[x, y] = null;
        }
    }

}
