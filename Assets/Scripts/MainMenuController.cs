using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] Button startButton;
    [SerializeField] Button quitButton;

    [Header("Scene Names")]
    [SerializeField] string battleSceneName = "InkfrontPrototype";

    void Awake()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(LoadBattleScene);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    public void LoadBattleScene()
    {
        SceneManager.LoadScene(battleSceneName);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
