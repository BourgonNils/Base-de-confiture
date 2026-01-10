using System.Collections;
using UnityEngine;


public class GameManager : Singleton<GameManager>
{

    public float waitBeforeNextLevel = 0.5f;
    private bool isLevelEnded = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isLevelEnded)
        {
            if (MenuPause.Instance.isGamePaused)
                MenuPause.Instance.resumeGame();
            else
                MenuPause.Instance.pauseGame();
        }
    }
    
    public void winLevel()
    {
        isLevelEnded = true;
        SceneManager.Instance.LoadNextScene();
    }

    public void ReloadGame()
    {
        isLevelEnded = false;
        MenuPause.Instance.resumeGame();
        SceneManager.Instance.ReloadCurrentScene();
    }

    public void QuitGame()
    {
        SceneManager.Instance.QuitGame();
    }
}
