using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text goalText;

    public void SetGoalText(TrashType type)
    {
        string question = type switch
        {
            TrashType.Bag => "생선뼈는 어떤 쓰레기통에 버려야 할까?",
            TrashType.PlasticBottle => "음료수 페트병은 어떤 쓰레기통에 버려야 할까?",
            TrashType.FoodWaste => "먹고 남은 떡볶이는 어떤 쓰레기통에 버려야 할까?",
            _ => "이 쓰레기는 어디에 버려야 할까?"
        };

        goalText.text = question;
    }
}
