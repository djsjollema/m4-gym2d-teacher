using UnityEngine;
using UnityEngine.Tilemaps;
using static UnityEditor.PlayerSettings;

public class Les2 : MonoBehaviour
{
    [SerializeField] Tilemap myTilemap;

    BoundsInt bounds;
    int width, heigth;
    int x0, y0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bounds = myTilemap.cellBounds;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            worldPosition.z = 0;
            Vector3Int cellPosition = myTilemap.WorldToCell(worldPosition);

            myTilemap.SetTileFlags(cellPosition, TileFlags.None);
            myTilemap.SetColor(cellPosition, Color.yellow);
        }
        
    }
}
