
using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class tileManager : MonoBehaviour
{
    [SerializeField] Tilemap myTilemap;
    BoundsInt cellBounds;
    int width;
    int height;

    int xstart;
    int ystart;

    int i = 0;
    int j = 0;


    void Start()
    {
        cellBounds = myTilemap.cellBounds;
        width = cellBounds.size.x;
        height = cellBounds.size.y;
        xstart = cellBounds.x;
        ystart = cellBounds.y;





        
    }

    private IEnumerator MyCellIterator()
    {
        isIterating = true;

        Vector3Int cellPos = new Vector3Int(i + xstart, j + ystart, 0);
        myTilemap.SetTileFlags(cellPos, TileFlags.None);
        myTilemap.SetColor(cellPos, Color.red);

        Vector3Int prevCell = new Vector3Int(cellPos.x - 1, cellPos.y - 1, 0);
        myTilemap.SetTileFlags(prevCell, TileFlags.None);
        myTilemap.SetColor(prevCell, Color.green);

        yield return new WaitForSeconds(2f);

        i++;
        j++;

        if (i >= width)
        {
            i = 0;
        }

        if (j >= height)
        {
            j = 0;
        }

        isIterating = false;
    }

    bool isIterating = false;

    void Update()
    {
        if (!isIterating)
        {
            StartCoroutine(MyCellIterator());
        }
        /*
        for (int x = 0; x < width; x++)
        {
            //
            for (int y = 0; y < height; y++)
            {


                Vector3Int cellPos = new Vector3Int(x + xstart, y + ystart, 0);
                myTilemap.SetTileFlags(cellPos, TileFlags.None);
                myTilemap.SetColor(cellPos,Color.red);

                Vector3Int prevCell = new Vector3Int(cellPos.x -1, cellPos.y -1, 0);
                myTilemap.SetTileFlags(prevCell, TileFlags.None);
                myTilemap.SetColor(prevCell, Color.green);
            }
        }

        /*
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 MousePosition = Input.mousePosition;
            Debug.Log($"de muis is in positie {MousePosition}");

            Vector3 WorldPosition = Camera.main.ScreenToWorldPoint( MousePosition );
            WorldPosition.z = 0;
            Debug.Log($"de muis is in wereldpositie {WorldPosition}");

            Vector3Int CellPosition = myTilemap.WorldToCell( WorldPosition );
            Debug.Log($"de Cell is in cellpositie {CellPosition}");
        }
        */
    }

    
}
