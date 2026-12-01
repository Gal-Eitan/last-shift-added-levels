
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MedicalItemButton : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private TextMeshProUGUI itemDescription;
    [SerializeField] private Button selectButton;

    public void Setup(MedicalItemData item, Action onSelected)
    {
        itemIcon.sprite = item.icon;
        itemName.text = item.itemName;
        itemDescription.text = item.Description;

        selectButton.onClick.RemoveAllListeners();

        selectButton.onClick.AddListener(() =>
        {
            onSelected?.Invoke();
        });
        selectButton.onClick.RemoveAllListeners();

        selectButton.onClick.AddListener(() =>
        {
            Debug.Log($"Clicked medical item: {item.itemName}");
            onSelected?.Invoke();
        });
    }
    
}
