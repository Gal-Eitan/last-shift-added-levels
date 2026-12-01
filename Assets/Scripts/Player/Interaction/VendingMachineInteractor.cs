
using UnityEngine;

[RequireComponent(typeof(NursePlayerController))]
public class VendingMachineIntercator : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;

    private NursePlayerController controller;
    private VendingMachine nearbyVendingMachine;

    public bool IsNearVendingMachine =>
        nearbyVendingMachine != null;

    private void Awake()
    {
        controller = GetComponent<NursePlayerController>();

        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();
    }

    private void OnEnable()
    {
        controller.onInteract.AddListener(Interact);
    }

    private void OnDisable()
    {
        controller.onInteract.RemoveListener(Interact);
        nearbyVendingMachine = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        VendingMachine machine =
            other.GetComponentInParent<VendingMachine>();

        if (machine != null)
        {
            nearbyVendingMachine = machine;

            Debug.Log("Vending machine detected!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        VendingMachine machine =
            other.GetComponentInParent<VendingMachine>();

        if (machine != null && machine == nearbyVendingMachine)
        {
            nearbyVendingMachine = null;

            Debug.Log("Left vending machine range.");
        }
    }

    public void Interact()
    {
        if (nearbyVendingMachine == null)
            return;

        if (playerStats == null)
        {
            Debug.LogError("PlayerStats reference is missing!");
            return;
        }

        nearbyVendingMachine.Interact(playerStats);

        Debug.Log("Used vending machine!");
    }
}
