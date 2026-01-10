using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : Singleton<MainMenuManager>
{


    [SerializeField]
    private Button startButton;


    void Start()
    {
        startButton.onClick.AddListener(onClickStartButton);
    }

    public void onClickStartButton()
    {
        Debug.Log("onClickStartButton");
        SceneManager.Instance.LoadNextScene();
    }
  
}
