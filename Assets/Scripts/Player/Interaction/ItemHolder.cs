using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AdaptivePerformance;

public class ItemHolder : MonoBehaviour
{
    [SerializeField]
    private string item_name = "item";

    [SerializeField] private ItemData itemData;

    public void SetItemData(ItemData data)
    {
        itemData = data;
    }

    public ItemData GetItemData()
    {
        return itemData;
    }

    public GameObject holdThisItem()
    {
        gameObject.SetActive(false);
        Debug.Log("held");
        return gameObject;
    }
    public string getName()
    {
        return item_name;
    }
}
