
using UnityEngine;

[RequireComponent(typeof(NursePlayerController))]
[RequireComponent(typeof(ItemInteractor))]
public class MedicalContainerInteractor : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private MedicalContainerUI containerUI;

    private NursePlayerController controller;
    private ItemInteractor itemInteractor;
    private MedicalContainer nearbyContainer;

    public bool IsNearMedicalContainer =>
        nearbyContainer != null;

    public bool IsMenuOpen =>
        containerUI != null && containerUI.IsOpen;

    private void Awake()
    {
        controller = GetComponent<NursePlayerController>();
        itemInteractor = GetComponent<ItemInteractor>();
    }

    private void OnEnable()
    {
        controller.onInteract.AddListener(Interact);
    }

    private void OnDisable()
    {
        controller.onInteract.RemoveListener(Interact);
        nearbyContainer = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        MedicalContainer container =
            other.GetComponentInParent<MedicalContainer>();

        if (container != null)
        {
            nearbyContainer = container;

            Debug.Log("Medical container detected!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        MedicalContainer container =
            other.GetComponentInParent<MedicalContainer>();

        if (container != null && container == nearbyContainer)
        {
            nearbyContainer = null;

            Debug.Log("Left medical container range.");
        }
    }

    public void Interact()
    {
        if (IsMenuOpen)
        {
            containerUI.Close();
            return;
        }

        if (nearbyContainer == null)
            return;

        Debug.Log("Interacting with medical container!");

        nearbyContainer.Interact(itemInteractor);
    }
}
