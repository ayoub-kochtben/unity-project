using UnityEngine;
  using UnityEngine.SceneManagement;

  public class MuseumMenu : MonoBehaviour
  {
      [Header("Panel to close on Continue")]
      public GameObject menuPanel;

      [Header("Scene Names")]
      public string spaceSceneName = "space scene";

      public void OnContinueClicked()
      {
          menuPanel.SetActive(false);
      }

      public void OnSwitchSceneClicked()
      {
          SceneManager.LoadScene(spaceSceneName);
      }

      public void OnQuitClicked()
      {
          Application.Quit();
          Debug.Log("Quit!");
      }
  }