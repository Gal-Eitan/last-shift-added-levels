
using System.Collections.Generic;
using UnityEngine;

public class MedicalContainer : MonoBehaviour
{
    [System.Serializable]
    public class ContainerItem
    {
        public MedicalItemData itemData;
        public GameObject itemPrefab;
    }

    [Header("Available Items")]
    [SerializeField]
    private List<ContainerItem> availableItems = new();

    [Header("UI")]
    [SerializeField]
    private MedicalContainerUI containerUI;

    public void Interact(ItemInteractor nurse)
    {
        if (nurse == null || containerUI == null)
            return;

        if (nurse.GetHeldItem() != null)
        {
            Debug.Log("The nurse is already holding an item.");
            return;
        }

        containerUI.Open(availableItems, nurse);
    }
}
