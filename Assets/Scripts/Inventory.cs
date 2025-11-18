using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public GameObject inventoryPrefab;
    public Transform inventoryParent;

    private int inventorySize = 4;
    private GameObject[,] inventoryItem; //first index represent the inventory icon. second index represent actual gameobject

    private const int weaponSlot = 0;
    private const int explosiveSlot = 1;
    private const int healthSlot = 2;
    private const int powerUpSlot = 3;

    void Start()
    {
        inventoryItem = new GameObject[inventorySize, 2];

        GenerateEmptyInventory();    
    }

    void GenerateEmptyInventory()
    {
        for (int i = 0; i < inventorySize; i++)
        {
            inventoryItem[i,0] = Instantiate(inventoryPrefab, inventoryParent);
            inventoryItem[i,0].GetComponent<InventoryItem>().SetIndex((i + 1).ToString());
        }
    }

    public void PickNewItem(GameObject go)
    {
        Item item = go.GetComponent<Item>();

        switch (item.instance.GetType().ToString())
        {
            case "WeaponBase":

                if(inventoryItem[weaponSlot, 1] != null)
                    Destroy(inventoryItem[weaponSlot, 1]);

                inventoryItem[weaponSlot,0].GetComponent<InventoryItem>().SetPickUpImage(((WeaponBase)item.instance).image);
                inventoryItem[weaponSlot, 0].GetComponent<InventoryItem>().ResetBulletCount();
                inventoryItem[weaponSlot, 0].GetComponent<InventoryItem>().AddBullet(((WeaponBase)item.instance).magazineSize);
                inventoryItem[weaponSlot,0].GetComponent<InventoryItem>().SetInfoText(((WeaponBase)item.instance).magazineSize.ToString());
                inventoryItem[weaponSlot,1] = go;
                break;

            case "HealthBase":

                if (inventoryItem[healthSlot, 1] != null)
                    Destroy(inventoryItem[healthSlot, 1]);

                inventoryItem[healthSlot, 0].GetComponent<InventoryItem>().SetPickUpImage(((HealthBase)item.instance).image);
                inventoryItem[healthSlot, 0].GetComponent<InventoryItem>().SetInfoText(((HealthBase)item.instance).health.ToString());
                inventoryItem[healthSlot, 1] = go;
                break;

            case "ExplosiveBase":

                if (inventoryItem[explosiveSlot, 1] != null)
                    Destroy(inventoryItem[explosiveSlot, 1]);

                inventoryItem[explosiveSlot, 0].GetComponent<InventoryItem>().SetPickUpImage(((ExplosiveBase)item.instance).image);
                inventoryItem[explosiveSlot, 0].GetComponent<InventoryItem>().SetInfoText(((ExplosiveBase)item.instance).radius.ToString());
                inventoryItem[explosiveSlot, 1] = go;
                break;

            case "PowerUpBase":

                if (inventoryItem[powerUpSlot, 1] != null)
                    Destroy(inventoryItem[powerUpSlot, 1]);

                inventoryItem[powerUpSlot, 0].GetComponent<InventoryItem>().SetPickUpImage(((PowerUpBase)item.instance).image);
                inventoryItem[powerUpSlot, 1] = go;
                break;

            case "BulletBase":
                inventoryItem[weaponSlot, 0].GetComponent<InventoryItem>().AddBullet(((BulletBase)item.instance).count);
                Destroy(go);
                break;
        }
    }

    public bool CanShoot()
    {
        if (inventoryItem[weaponSlot, 0].GetComponent<InventoryItem>().HasItem() && inventoryItem[weaponSlot, 0].GetComponent<InventoryItem>().IsBulletAvailabe())
        {
            inventoryItem[weaponSlot, 0].GetComponent<InventoryItem>().AddBullet(-1);
            return true;
        }
        return false;
    }

    public int UseHealth()
    {
        if(inventoryItem[healthSlot, 0].GetComponent<InventoryItem>().HasItem())
        {
            AudioManager.instance.PlayHealthUse();
            inventoryItem[healthSlot, 0].GetComponent<InventoryItem>().UseItem();
            return ((HealthBase)inventoryItem[healthSlot, 1].GetComponent<Item>().instance).health;
        }
        return 0;
    }

    public int UseExplosive()
    {
        if (inventoryItem[explosiveSlot, 0].GetComponent<InventoryItem>().HasItem())
        {
            AudioManager.instance.PlayExplosion();
            inventoryItem[explosiveSlot, 0].GetComponent<InventoryItem>().UseItem();
            return ((ExplosiveBase)inventoryItem[explosiveSlot, 1].GetComponent<Item>().instance).damage;
        }
        return 0;
    }

    public int GetWeaponDamage()
    {
       return ((WeaponBase)inventoryItem[weaponSlot, 1].GetComponent<Item>().instance).weaponDamage;
    }

    public float GetWeaponDelay()
    {
        if (inventoryItem[weaponSlot, 1] == null)
            return 10000;

       var delay = ((WeaponBase)inventoryItem[weaponSlot, 1].GetComponent<Item>().instance).bulletPerSecond;
       return 1 / delay;
    }
}
