
using System.Collections.Generic;
using UnityEngine;

public class MedicalContainerUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Transform itemListContent;
    [SerializeField] private MedicalItemButton itemButtonPrefab;

    private ItemInteractor currentNurse;

    public bool IsOpen => menuPanel.activeSelf;

    private void Awake()
    {
        menuPanel.SetActive(false);
    }

    public void Open(
        List<MedicalContainer.ContainerItem> items,
        ItemInteractor nurse)
    {
        if (IsOpen)
            return;

        currentNurse = nurse;

        ClearButtons();

        foreach (var entry in items)
        {
            if (entry == null ||
                entry.itemData == null ||
                entry.itemPrefab == null)
                continue;

            MedicalItemButton button = Instantiate(
                itemButtonPrefab,
                itemListContent
            );

            button.Setup(
                entry.itemData,
                () => SelectItem(entry)
            );
        }

        menuPanel.SetActive(true);
    }

    private void SelectItem(
        MedicalContainer.ContainerItem entry)
    {
        if (!IsOpen || currentNurse == null)
            return;

        if (currentNurse.GetHeldItem() != null)
            return;

        GameObject item = Instantiate(entry.itemPrefab);

        if (currentNurse.TryHoldItem(item))
        {
            Close();
        }
        else
        {
            Destroy(item);
        }
    }

    public void Close()
    {
        menuPanel.SetActive(false);
        currentNurse = null;

        ClearButtons();
    }

    private void ClearButtons()
    {
        foreach (Transform child in itemListContent)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }
    }
}
