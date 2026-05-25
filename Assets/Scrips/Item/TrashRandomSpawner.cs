using UnityEngine;
using System.Linq;

public class TrashRandomSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs; // Bag, PlasticBottle, FoodWaste (총 3개)
    public Transform[] spawnPoints;   // 소환 위치 후보들
    public UIManager uiManager;


    private TrashType goalTrash;

    void Start()
    {
        if (trashPrefabs.Length != 3)
        {
            Debug.LogError("trashPrefabs 배열에는 반드시 3개(Bag, PlasticBottle, FoodWaste)가 있어야 합니다.");
            return;
        }

        int goalIndex = Random.Range(0, 3);
        goalTrash = trashPrefabs[goalIndex].GetComponent<TrashItem>().type;
        uiManager?.SetGoalText(goalTrash);
        Debug.Log($"목표 쓰레기: {goalTrash}");

        if (spawnPoints.Length < 3)
        {
            Debug.LogError("SpawnPoint는 최소 3개 필요합니다.");
            return;
        }

        Transform[] selectedPoints = spawnPoints.OrderBy(x => Random.value).Take(3).ToArray();

        for (int i = 0; i < 3; i++)
        {
            GameObject go = Instantiate(trashPrefabs[i], selectedPoints[i].position, Quaternion.identity);
            TrashItem item = go.GetComponent<TrashItem>();
            item.isGoalItem = (i == goalIndex); // 목표만 true
        }
    }

    public TrashType GetGoalTrash() => goalTrash; // ✅ 추가된 getter
}
