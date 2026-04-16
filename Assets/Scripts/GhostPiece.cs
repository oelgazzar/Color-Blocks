using System.Collections.Generic;
using UnityEngine;

public class GhostPiece : MonoBehaviour
{
    readonly List<Block> _blocks = new();

    public void Init(ShapeData shape, Block blockPrefab, Sprite blockColor)
    {
        foreach (var blockData in shape.BlockData)
        {
            var block = Instantiate(blockPrefab, transform);
            block.transform.localPosition = (Vector2)blockData;
            
            var spriteRenderer = block.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = blockColor;
            spriteRenderer.color = Color.white * .7f;
            spriteRenderer.sortingOrder = -1;

            _blocks.Add(block);
        }
    }
}
