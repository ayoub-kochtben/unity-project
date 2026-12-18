using UnityEngine;
  using UnityEngine.SceneManagement;

  public class MainMenu : MonoBehaviour
  {
      [Header("Panels")]
      public GameObject guidePanel;
      public GameObject aboutPanel;
      public GameObject menuPanel;

      [Header("Scene Names")]
      public string museumSceneName = "SampleScene";
      public string spaceSceneName = "space scene";

      void Start()
      {
          if (guidePanel != null) guidePanel.SetActive(false);
          if (aboutPanel != null) aboutPanel.SetActive(false);
          if (menuPanel != null) menuPanel.SetActive(false);
      }

      // Main Menu
      public void OnStartClicked()
      {
          SceneManager.LoadScene(museumSceneName);
      }

      public void OnGuideClicked()
      {
          guidePanel.SetActive(true);
          if (aboutPanel != null) aboutPanel.SetActive(false);
      }

      public void OnAboutClicked()
      {
          aboutPanel.SetActive(true);
          if (guidePanel != null) guidePanel.SetActive(false);
      }

      public void OnCloseGuide()
      {
          guidePanel.SetActive(false);
      }

      public void OnCloseAbout()
      {
          aboutPanel.SetActive(false);
      }

      // In-Museum Menu
      public void OpenMenu()
      {
          menuPanel.SetActive(true);
          if (guidePanel != null) guidePanel.SetActive(false);
          if (aboutPanel != null) aboutPanel.SetActive(false);
      }

      public void ContinueGame()
      {
          menuPanel.SetActive(false);
      }

      public void OnSwitchSceneClicked()
      {
          SceneManager.LoadScene(spaceSceneName);
      }
        public void OnSwitchScene1Clicked()
      {
          SceneManager.LoadScene(museumSceneName);
      }

      // Shared
      public void OnQuitClicked()
      {
          Application.Quit();
          Debug.Log("Quit pressed");

          #if UNITY_EDITOR
          UnityEditor.EditorApplication.isPlaying = false;
          #endif
      }
  }