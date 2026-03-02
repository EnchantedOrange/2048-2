using UnityEngine;
using UnityEngine.SceneManagement;

public class BackButton : MonoBehaviour
{
    const string gameSceneName = "Game";

    public void OnPress()
    {
        if (SettingsController.instance.WasSettingChanged())
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(gameSceneName);

            unloadOp.completed += (AsyncOperation op) =>
            {
                SceneManager.LoadScene(gameSceneName);
            };
        }
        else
        {
            AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());

            unloadOp.completed += (AsyncOperation op) =>
            {
                Scene gameScene = SceneManager.GetSceneByName(gameSceneName);
                SceneManager.SetActiveScene(gameScene);

                foreach (GameObject root in gameScene.GetRootGameObjects())
                {
                    root.SetActive(true);
                }
            };
        }
    }
}