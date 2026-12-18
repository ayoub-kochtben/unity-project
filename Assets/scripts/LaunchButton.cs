using UnityEngine;
using UnityEngine.SceneManagement;

public class LaunchButton : MonoBehaviour
{
    public string spaceSceneName = "space scene";

    public void OnLaunchClicked()
    {
        // Force destroy everything before switching
        Time.timeScale = 1f;
        SceneManager.LoadScene(spaceSceneName, LoadSceneMode.Single);
    }
}