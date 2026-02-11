using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerStatus player;
    public int TimeSlot = 10; // 1日の行動スロット
    public bool IsEvening = false;

    void Start()
    {
        StartDay();
    }

    public void StartDay()
    {
        TimeSlot = 10;
        IsEvening = false;
        // ...必要なら日付や天気の初期化...
    }

    public void ExecuteAction(int hpCost, int mpCost, int timeCost)
    {
        if (TimeSlot >= timeCost && player.HP > 0 && player.MP > 0)
        {
            player.HP -= hpCost;
            player.MP -= mpCost;
            TimeSlot -= timeCost;
            if (TimeSlot <= 0)
            {
                EveningPhase();
            }
        }
    }

    public void EveningPhase()
    {
        IsEvening = true;
        // ここで定時・残業・徹夜の選択UI表示など
    }

    public void EndDay(bool isOverwork, bool isAllNight)
    {
        player.DayCount++;
        if (isAllNight)
        {
            TimeSlot = 10;
            player.HP = Mathf.Max(player.HP - 20, 0); // 最大HPデバフ例
            player.MP = 0;
        }
        else if (isOverwork)
        {
            TimeSlot = 5;
            player.HP = Mathf.Min(player.HP, 70);
            player.MP = Mathf.Min(player.MP, 70);
        }
        else
        {
            TimeSlot = 10;
            player.HP = 100;
            player.MP = 100;
        }
        IsEvening = false;
    }
}
