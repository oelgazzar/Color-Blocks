using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using System;

public class Polyomino : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    [SerializeField] Block _blockPrefab;
    [SerializeField] GhostPiece _ghostPrefab;
    [SerializeField] Sprite[] _blockColors;

    List<Block> _blocks = new();

    Vector2 _dragOffset;
    GhostPiece _ghost;
    Sprite _blockColor;
    bool _canBeLocked;
    Vector3 _startPos;

    public void Init(ShapeData shape)
    {
        _blockColor = _blockColors[UnityEngine.Random.Range(0, _blockColors.Length)];
        var xMax = 0;
        var yMax = 0;

        foreach (var blockData in shape.BlockData)
        {
            var block = Instantiate(_blockPrefab, transform);
            block.transform.localPosition = (Vector2)blockData;
            var spriteRenderer = block.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = _blockColor;
            _blocks.Add(block);

            xMax = Mathf.Max(xMax, blockData.x);
            yMax = Mathf.Max(yMax, blockData.y);

        }
        AddCollider(xMax, yMax);
        CreateGhost(shape);
    }

    private void CreateGhost(ShapeData shape)
    {
        _ghost = Instantiate(_ghostPrefab, transform);
        _ghost.Init(shape, _blockPrefab, _blockColor);
        _ghost.gameObject.SetActive(false);
    }

    private void AddCollider(int xMax, int yMax)
    {
        var collider = gameObject.AddComponent<BoxCollider2D>();

        float blockWidth = 1;
        float blockHeight = 1;
        float endX = xMax + blockWidth;
        float endY = yMax + blockHeight;
        float centerX = endX / 2;
        float centerY = endY / 2;
        float width = endX;
        float height = endY;


        collider.size = new Vector2(width, height);
        collider.offset = new Vector2(centerX - blockWidth / 2, centerY - blockHeight / 2);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(eventData.position);
        transform.position = worldPos - _dragOffset;

        if (GridManager.Instance.TrySnap(_blocks, out var offsetFromCenter))
        {
            _ghost.gameObject.SetActive(true);
            _ghost.transform.position = (Vector2)transform.position + offsetFromCenter;
            _canBeLocked = true;
        } else
        {
            _ghost.gameObject.SetActive(false);
            _canBeLocked = false;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if(_canBeLocked)
        {
            GridManager.Instance.LockPiece(_blocks);
            Destroy(gameObject);
        } else
        {
            transform.position = _startPos;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(eventData.position);
        _dragOffset = worldPos - (Vector2) transform.position;
        _startPos = transform.position;
    }
}
