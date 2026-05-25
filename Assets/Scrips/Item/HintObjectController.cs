using UnityEngine;

public class HintObjectController : MonoBehaviour
{
    public GameObject fishbone;
    public GameObject bottle;
    public GameObject tteokbokki;
    public GameObject hintCameraObj;

    private float timer = 0f;
    private float delay = 30f;
    private bool shown = false;
    private GameObject activeHintObject;
    private GameTimer gameTimer;

    void Start()
    {
        fishbone.SetActive(false);
        bottle.SetActive(false);
        tteokbokki.SetActive(false);
        hintCameraObj.SetActive(false);

        gameTimer = FindObjectOfType<GameTimer>();
    }

    void Update()
    {
        // ✅ 게임 끝났으면 무조건 꺼지게!
        if (gameTimer != null && gameTimer.IsGameEnded())
        {
            if (shown) HideHintObject();
            enabled = false;
            return;
        }

        if (shown) return;

        timer += Time.deltaTime;
        if (timer >= delay)
        {
            ShowHintObject();
            shown = true;
        }

    }

    void ShowHintObject()
    {
        hintCameraObj.SetActive(true);

        TrashType type = FindObjectOfType<TrashRandomSpawner>().GetGoalTrash();
        switch (type)
        {
            case TrashType.Bag:
                fishbone.SetActive(true); activeHintObject = fishbone; break;
            case TrashType.PlasticBottle:
                bottle.SetActive(true); activeHintObject = bottle; break;
            case TrashType.FoodWaste:
                tteokbokki.SetActive(true); activeHintObject = tteokbokki; break;
        }

        Invoke(nameof(HideHintObject), 5f);
    }

    void HideHintObject()
    {
        if (hintCameraObj != null)
            hintCameraObj.SetActive(false);
        if (activeHintObject != null)
            activeHintObject.SetActive(false);
    }
}
