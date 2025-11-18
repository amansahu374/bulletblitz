using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(GroundGenerator))]
public class RandomItemGenerator : MonoBehaviour
{
    public GameObject dropItemPrefab;
    [SerializeField] int weaponIndex = 0;
    [SerializeField] private float timeToSpawnNewItem = 5f;

    public List<ScriptableObject> items;

    IEnumerator Start()
    {
        GenerateItem(weaponIndex);
        GenerateItem(weaponIndex);
        GenerateItem(weaponIndex);

        while (true)
        {
            yield return new WaitForSeconds(timeToSpawnNewItem);
            GenerateItem();

            //random 20% chance of receiving extra item
            if(Random.Range(0f, 1f) < 0.2f)
                GenerateItem();
        }
    }


    void GenerateItem(int index = -1)
    {
        
        int randomIndex = Random.Range(0, items.Count);
        
        if (index != -1)
            randomIndex = index;

        var tile = GetComponent<GroundGenerator>().GetRandomTile();
        var RandomItem = Instantiate(items[randomIndex]);

        Vector3 pos = tile.transform.position;
        pos.y += 1;

        var obj = Instantiate(dropItemPrefab);
        obj.transform.position = pos;
        obj.GetComponent<Item>().Init(RandomItem);
        AudioManager.instance.PlayPopup();
    }
}
