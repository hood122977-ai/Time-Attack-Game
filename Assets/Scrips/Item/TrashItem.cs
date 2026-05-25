using UnityEngine;

public class TrashItem : MonoBehaviour
{
    public TrashType type;
    public bool isGoalItem = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isGoalItem || !other.CompareTag("Player")) return;

        FindObjectOfType<GameTimer>().SetCleared();
        Destroy(gameObject);
    }
}
