using QuantumTek.SimpleMenu;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundGenerator : MonoBehaviour
{
    public GameObject groundPrefab;

    //generating a fixed size ground
    private Vector2Int coordinates = new Vector2Int(30, 30);
    private GameObject[,] allTiles;

    // Start is called before the first frame update
    void Start()
    {
        allTiles = new GameObject[coordinates.x, coordinates.y];
        GenerateGround();
    }

    void GenerateGround()
    {
        for (int i = 0; i < coordinates.x; i++)
        {
            for (int j = 0; j < coordinates.y; j++)
            {
                var obj = Instantiate(groundPrefab, transform);
                obj.transform.position = new Vector3(i, 0, j);
                allTiles[i, j] = obj;
            }
        }

    }

    public GameObject GetRandomTile()
    {
        var x = Random.Range(0, coordinates.x);
        var y = Random.Range(0, coordinates.y);

        return allTiles[x, y];
    }

}
