using UnityEngine;
using TMPro;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private GameObject continueButton;

    public void ShowMessage(
        string title,
        string description,
        bool showButton = false)
    {
        panel.SetActive(true);

        titleText.text = title;
        descriptionText.text = description;

        continueButton.SetActive(showButton);
    }

    public void Hide()
    {
        panel.SetActive(false);
    }
}