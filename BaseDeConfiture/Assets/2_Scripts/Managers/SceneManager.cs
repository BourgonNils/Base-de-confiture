
using System.Collections;
using UnityEditorInternal;
using UnityEngine;

public class SceneManager : Singleton<SceneManager>
{


    [SerializeField] Animator myAnimator;
    // Durée des animations de transition
    [SerializeField] float transitionTime = 0.5f;
    [SerializeField] float waitBeforeNextLevel = 0.5f;

    public void ReloadCurrentScene()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        this.CustomLoadScene(currentSceneIndex);
    }


    public void LoadNextScene()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings)
            this.CustomLoadScene(nextSceneIndex);
        else
            Debug.LogWarning("Dernière scène atteinte");

    }

    public void CustomLoadScene(int sceneIndex)
    {
        StartCoroutine(CustomLoadCoroutine(sceneIndex));
    }

    private IEnumerator CustomLoadCoroutine(int sceneIndex)
    {
        myAnimator.SetTrigger("levelEnd");
        yield return new WaitForSeconds(transitionTime);
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneIndex);
        myAnimator.SetTrigger("newLevelStart");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public bool IsLastScene()
    {
        int currentSceneIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        int totalScenesInBuild = UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings;
        return currentSceneIndex == totalScenesInBuild - 1;
    }


}
