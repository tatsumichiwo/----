using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    public int HP = 100;         // 最大100
    public int MP = 100;         // 最大100
    public int Money = 100000;   // 予算（初期値例）
    public int DayCount = 1;     // 経過日数
    public float WorkSpeed       // 体力依存の作業効率（0.5 ~ 1.2）
    {
        get
        {
            if (HP <= 30)
                return 0.6f; // HP低下時の効率
            else if (HP >= 90)
                return 1.2f; // HP高い時の効率
            else
                return 1.0f; // 通常効率
        }
    }
}
