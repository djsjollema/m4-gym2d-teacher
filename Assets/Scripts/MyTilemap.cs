using UnityEngine;
using UnityEngine.Tilemaps;

public class MyTilemap : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;

    void Start()
    {
        BoundsInt bounds = tilemap.cellBounds;
        Debug.Log("Tilemap bounds: " + bounds);

        Vector3Int position = bounds.position;
        Debug.Log("Tilemap position: " + position);

        int sizeX = bounds.size.x;
        int sizeY = bounds.size.y;

        Debug.Log("Tilemap size: " + sizeX + "  x" + sizeY);

    }

    void Update()
    {
        
    }
}
