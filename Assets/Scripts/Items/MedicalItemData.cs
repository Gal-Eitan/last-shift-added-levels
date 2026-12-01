
using UnityEngine;

[CreateAssetMenu(
    fileName = "NewMedicalItem",
    menuName = "Hospital/Medical Item"
)]
public class MedicalItemData : ItemData
{
    [SerializeField, TextArea(3, 6)]
    private string description;

    public string Description => description;
}
