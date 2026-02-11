using UnityEngine;
using UnityEngine.UI;
using TMPro;       　   // 2. これがTextMeshPro用（これがあるか確認！）

public class StatusUI : MonoBehaviour
{
    public PlayerStatus playerStatus;
    public Slider hpSlider;
    public Slider mpSlider;
    public TMP_Text timeSlotText;
    public TMP_Text hpText;
    public TMP_Text mpText;
    public int maxTimeSlot = 10;
    public int currentTimeSlot = 0;

    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (playerStatus != null)
        {
            if (hpSlider != null)
            {
                hpSlider.maxValue = 100;
                hpSlider.value = playerStatus.HP;
            }
            if (mpSlider != null)
            {
                mpSlider.maxValue = 100;
                mpSlider.value = playerStatus.MP;
            }
            if (hpText != null)
            {
                hpText.text = $"{playerStatus.HP} / 100";
            }
            if (mpText != null)
            {
                mpText.text = $"{playerStatus.MP} / 100";
            }
            if (timeSlotText != null)
            {
                timeSlotText.text = $"TimeSlot: {currentTimeSlot}/{maxTimeSlot}";
            }
        }
    }

    public void SetTimeSlot(int slot)
    {
        currentTimeSlot = slot;
        UpdateUI();
    }
}
