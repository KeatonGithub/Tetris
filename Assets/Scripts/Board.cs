using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Board : MonoBehaviour
{
    public Piece piecePrefab;
    public TetrominoData[] tetrominos;
    Piece activePiece;
    public Tilemap tilemap;
    public Vector2Int boardSize;
    public Vector2Int startPosition;


    private void Start()
    {
        SpawnPiece();
    }

    public void SpawnPiece()
    {
        activePiece = Instantiate(piecePrefab);
        Tetromino t = (Tetromino)Random.Range(0, tetrominos.Length);
        activePiece.Initialize(this, t);
        Set(activePiece);
    }
    // set will colour in the tiles for a piece
    public void Set(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + piece.position);
            tilemap.SetTile(cellPosition, piece.data.tile);

        }
    }
    public void Clear(Piece piece)
    {
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + piece.position);
            tilemap.SetTile(cellPosition,  null);

        }
    }

    public bool IsPositionValid(Piece piece, Vector2Int position)
    {
        int left = -boardSize.x / 2;
        int right = boardSize.x / 2;
        int bottom = -boardSize.y / 2;
        int top = boardSize.y / 2;
        for (int i = 0; i < piece.cells.Length; i++)
        {
            Vector3Int cellPosition = (Vector3Int)(piece.cells[i] + position);

        if (cellPosition.x  < left || cellPosition.x >= right ||
                cellPosition.y < bottom || cellPosition.y >= top) return false; 
            if (tilemap.HasTile(cellPosition)) return false;
        }
        return true;
    }
}
