using UnityEngine;

public class Row : MonoBehaviour
{
    public Tile[] tiles { get; private set; }

    public string word
    {
        get
        {
            string s = "";
            foreach (Tile t in tiles) s += t.letter;
            return s;
        }
    }

    private void Awake()
    {
        tiles = GetComponentsInChildren<Tile>();
    }
}