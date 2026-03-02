using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsButton : MonoBehaviour
{
    [SerializeField] GameController gameController;

    const string settingsSceneName = "Settings";

    public void OnPress()
    {
        if (!gameController.AllowActions) return;

        Scene currentScene = SceneManager.GetActiveScene();
        foreach (GameObject root in currentScene.GetRootGameObjects())
        {
            root.SetActive(false);
        }

        AsyncOperation loadOp = SceneManager.LoadSceneAsync(settingsSceneName, LoadSceneMode.Additive);
        loadOp.completed += (AsyncOperation op) =>
        {
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(settingsSceneName));
        };
    }
}