using UnityEngine;
using UnityEngine.Events;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private TutorialUI tutorialUI;

    [Header("Tutorial Events")]
    [SerializeField] private UnityEvent onFirstRequest;
    [SerializeField] private UnityEvent onHungerStage;
    [SerializeField] private UnityEvent onWakefulnessStage;
    [SerializeField] private UnityEvent onTutorialCompleted;

    [Header("Tutorial Arrows")]
    [SerializeField] private GameObject patientArrow;
    [SerializeField] private GameObject[] itemSpawnerArrows;
    [SerializeField] private GameObject foodArrow;
    [SerializeField] private GameObject drinkArrow;

    public TutorialStage CurrentStage { get; private set; }

    private void Start()
    {
        SetStage(TutorialStage.Introduction);
    }

    private void SetStage(TutorialStage stage)
    {
        CurrentStage = stage;

        UpdateArrows(stage);

        switch (stage)
        {
            case TutorialStage.Introduction:
                tutorialUI.ShowMessage(
                    "Welcome to Last Shift!",
                    "Respond to patient requests while managing " +
                    "your hunger and wakefulness.",
                    true
                );
                break;

            case TutorialStage.FirstRequest:
                tutorialUI.ShowMessage(
                    "First request",
                    "Check what the patient needs."
                );

                onFirstRequest?.Invoke();
                break;

            case TutorialStage.GrabItem:
                tutorialUI.ShowMessage(
                    "Find the item",
                    "Pick up the requested item from a supply station."
                );
                break;

            case TutorialStage.DeliverItem:
                tutorialUI.ShowMessage(
                    "Deliver the item",
                    "Return to the patient with the requested item."
                );
                break;

            case TutorialStage.Hunger:
                tutorialUI.ShowMessage(
                    "Hunger",
                    "Use the food vending machine."
                );

                onHungerStage?.Invoke();
                break;

            case TutorialStage.Wakefulness:
                tutorialUI.ShowMessage(
                    "Wakefulness",
                    "Use the drinks vending machine."
                );

                onWakefulnessStage?.Invoke();
                break;

            case TutorialStage.Completed:
                tutorialUI.Hide();
                onTutorialCompleted?.Invoke();
                break;
        }
    }

    public void OnIntroductionFinished()
    {
        if (CurrentStage == TutorialStage.Introduction)
            SetStage(TutorialStage.FirstRequest);
    }

    public void OnRequestInspected()
    {
        if (CurrentStage == TutorialStage.FirstRequest)
            SetStage(TutorialStage.GrabItem);
    }

    public void OnCorrectItemPickedUp()
    {
        if (CurrentStage == TutorialStage.GrabItem)
            SetStage(TutorialStage.DeliverItem);
    }

    public void OnRequestFulfilled()
    {
        if (CurrentStage == TutorialStage.DeliverItem)
            SetStage(TutorialStage.Hunger);
    }

    public void OnFoodConsumed()
    {
        if (CurrentStage == TutorialStage.Hunger)
            SetStage(TutorialStage.Wakefulness);
    }

    public void OnDrinkConsumed()
    {
        if (CurrentStage == TutorialStage.Wakefulness)
            SetStage(TutorialStage.Completed);
    }
    private void OnEnable()
    {
        TutorialEvents.RequestInspected += OnRequestInspected;
        TutorialEvents.CorrectItemPickedUp += OnCorrectItemPickedUp;
        TutorialEvents.RequestFulfilled += OnRequestFulfilled;
        TutorialEvents.FoodConsumed += OnFoodConsumed;
        TutorialEvents.DrinkConsumed += OnDrinkConsumed;
    }

    private void OnDisable()
    {
        TutorialEvents.RequestInspected -= OnRequestInspected;
        TutorialEvents.CorrectItemPickedUp -= OnCorrectItemPickedUp;
        TutorialEvents.RequestFulfilled -= OnRequestFulfilled;
        TutorialEvents.FoodConsumed -= OnFoodConsumed;
        TutorialEvents.DrinkConsumed -= OnDrinkConsumed;
    }

    private void HideAllArrows()
    {
        patientArrow.SetActive(false);
        foodArrow.SetActive(false);
        drinkArrow.SetActive(false);

        foreach (GameObject arrow in itemSpawnerArrows)
        {
            arrow.SetActive(false);
        }
    }

    private void UpdateArrows(TutorialStage stage)
    {
        HideAllArrows();

        switch (stage)
        {
            case TutorialStage.FirstRequest:
            case TutorialStage.DeliverItem:
                patientArrow.SetActive(true);
                break;

            case TutorialStage.GrabItem:
                foreach (GameObject arrow in itemSpawnerArrows)
                {
                    arrow.SetActive(true);
                }
                break;

            case TutorialStage.Hunger:
                foodArrow.SetActive(true);
                break;

            case TutorialStage.Wakefulness:
                drinkArrow.SetActive(true);
                break;
        }
    }
}