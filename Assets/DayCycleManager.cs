using UnityEngine;
using UnityEngine.UI;

public class DayCycleManager : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject goHomePanel;
    public Button regularButton;
    public Button overtimeButton;
    public Button allNightButton;

    void Start()
    {
        if (regularButton != null) regularButton.onClick.AddListener(OnRegularGoHome);
        if (overtimeButton != null) overtimeButton.onClick.AddListener(OnOvertime);
        if (allNightButton != null) allNightButton.onClick.AddListener(OnAllNight);
        HideGoHomePanel();
    }

    public void ShowGoHomePanel()
    {
        if (goHomePanel != null)
            goHomePanel.SetActive(true);
    }

    public void HideGoHomePanel()
    {
        if (goHomePanel != null)
            goHomePanel.SetActive(false);
    }

    public void OnRegularGoHome()
    {
        gameManager.EndDay(false, false); // 定時
        HideGoHomePanel();
    }

    public void OnOvertime()
    {
        gameManager.EndDay(true, false); // 残業
        HideGoHomePanel();
    }

    public void OnAllNight()
    {
        gameManager.EndDay(false, true); // 徹夜
        HideGoHomePanel();
    }
}
