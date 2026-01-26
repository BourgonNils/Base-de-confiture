using System.Collections;
using UnityEngine;


public class GameManager : Singleton<GameManager>
{



    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)  )
        {
            if (MenuPause.Instance.isGamePaused)
                MenuPause.Instance.resumeGame();
            else
                MenuPause.Instance.pauseGame();
        }
    }
    


    public void ReloadGame()
    {
        MenuPause.Instance.resumeGame();
        SceneManager.Instance.ReloadCurrentScene();
    }

    public void QuitGame()
    {
        SceneManager.Instance.QuitGame();
    }
}
