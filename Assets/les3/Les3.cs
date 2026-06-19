using UnityEngine;
using UnityEngine.Tilemaps;

public class Les3 : MonoBehaviour
{
    [SerializeField] Tilemap myTilemap;
    BoundsInt bounds;
    int width, height;
    int x0, y0;

    void Start()
    {
        bounds = myTilemap.cellBounds;
        width = bounds.size.x;
        height = bounds.size.y;
        x0 = bounds.xMin;
        y0 = bounds.yMin;

    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            Vector3 worldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
            worldPosition.z = 0;
            Vector3Int cellPosition = myTilemap.WorldToCell(worldPosition);


            for(int i = 0 + x0; i < bounds.size.x; i++)
            {
                for (int j = 0 + y0; j < bounds.size.y; j++)
                {
                    Vector3Int pos = new Vector3Int(i, j, 0);
                    myTilemap.SetTileFlags(pos, TileFlags.None);

                    if (pos == cellPosition)
                    {
                        myTilemap.SetColor(pos,Color.red);
                    } else
                    {
                        myTilemap.SetColor(pos, Color.white);
                    }
                }
            }
        }
        
    }
}
