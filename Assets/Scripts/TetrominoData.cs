using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum Tetromino { I, O, T, J, L, S, Z, B }

[Serializable]
public struct TetrominoData
{

    public Tetromino tetromino;
    public Vector2Int[] cells;
    public Tile tile;
}