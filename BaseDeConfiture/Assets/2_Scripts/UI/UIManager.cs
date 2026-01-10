
using UnityEngine;
using UnityEngine.UI;

public class UIManager : Singleton<UIManager>
{
 

    [SerializeField]
    private Button pauseButton;


    public void Start()
    {
        pauseButton.onClick.AddListener(onCLickPauseBtn);
    }

    public void onCLickPauseBtn()
    {
        Debug.Log("onCLickPauseBtn " + this.gameObject.name);
        MenuPause.Instance.pauseGame();
    }

}
