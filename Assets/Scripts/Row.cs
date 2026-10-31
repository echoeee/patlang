using System;
using UnityEngine;

public class Row : MonoBehaviour
{
    public Tile[] tiles { get; private set; }

    public String word { 
        get
        {
            String word = "";
            for (int i = 0; i < tiles.Length; i++)
            {
                word += tiles[i].letter;
            }

            return word;
        }
    }

    private void Awake()
    {
        tiles = GetComponentsInChildren<Tile>();
    }
}
