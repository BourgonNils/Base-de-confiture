using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class MenuPause : Singleton<MenuPause>
{


    public bool isGamePaused { get; private set; }

    [SerializeField]
    private Button reprendreButton;

    [SerializeField]
    private Button recommencerButton;

    [SerializeField]
    private Button mainMenuButton;

    void Start()
    {
        if(mainMenuButton       == null ||
            recommencerButton   == null ||
            reprendreButton     == null)
        {
            Debug.LogWarning("OULA IL FAUT METTRE LES BOUTONS");
        } 

        reprendreButton.onClick.AddListener(onClickResumeBtn);
        recommencerButton.onClick.AddListener(onClickRestartBtn);
        mainMenuButton.onClick.AddListener(onClickMenuBtn);
    }
    public void pauseGame()
    {
        if (isGamePaused)
            return;
 
        isGamePaused = true;
        Time.timeScale = 0f;
  
        this.gameObject.SetActive(true);
        this.GetComponent<CanvasGroup>().alpha = 1;
    }

    public void resumeGame()
    {
        if (!isGamePaused)
            return;

        isGamePaused = false;
        Time.timeScale = 1f;

        this.gameObject.SetActive(false);
        this.GetComponent<CanvasGroup>().alpha = 0;
    }


    void onClickResumeBtn()
    {
        resumeGame();
    }

     void onClickRestartBtn()
    {
        GameManager.Instance.ReloadGame();
    }

    public void onClickMenuBtn()
    {
        SceneManager.Instance.CustomLoadScene(0);
    }

   
}
