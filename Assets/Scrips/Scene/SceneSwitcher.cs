using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void GoToStartScene() => SceneLoader.Load(SceneNames.Start);
    public void GoToGameScene() => SceneLoader.Load(SceneNames.Game1);
    public void GoToSettingScene() => SceneLoader.Load(SceneNames.Setting);
    public void GoToShopScene() => SceneLoader.Load(SceneNames.Shop);
    public void ReloadScene() => SceneLoader.Reload();

    public void GoToNextMiniGame()
    {
        string current = SceneManager.GetActiveScene().name;
        int index = System.Array.IndexOf(SceneNames.MiniGames, current);

        if (index >= 0 && index < SceneNames.MiniGames.Length - 1)
        {
            string nextScene = SceneNames.MiniGames[index + 1];
            SceneLoader.Load(nextScene);
        }
        else
        {
            SceneLoader.Load(SceneNames.Start); // 마지막이면 타이틀로
        }
    }
}
