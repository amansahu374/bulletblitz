using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour
{
    public Image itemImage;
    public TextMeshProUGUI indexText;
    public GameObject info;
    public TextMeshProUGUI infoText;

    private int bulletCount = 0;

    public void SetPickUpImage(Sprite image)
    {
        itemImage.sprite = image;
    }

    public bool HasItem()
    {
        return itemImage.sprite != null;
    }
    public void UseItem()
    {
        itemImage.sprite = null;
        SetInfoText("");
    }
    public void SetIndex(string index)
    {
        indexText.text = index;
    }

    public void AddBullet(int count)
    {
        bulletCount += count;
        SetInfoText(bulletCount.ToString());
    }

    public bool IsBulletAvailabe()
    {
        return bulletCount > 0;
    }

    public void ResetBulletCount()
    {
        bulletCount = 0;
    }

    public void SetInfoText(string text)
    {
        if (text == "")
        {
            info.SetActive(false);
        }
        else
        {
            info.SetActive(true);
            infoText.text = "+" + text;
        }
    }
}
