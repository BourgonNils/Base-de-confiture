using System.Collections;
using UnityEngine;


public class Delayer : Singleton<MonoBehaviour>
{
    
    // Fonction réutilisable pour attendre puis appeler une autre fonction
    public static void DelayThenCall(MonoBehaviour caller, float delay, System.Action callback)
    {
        caller.StartCoroutine(DelayCoroutine(delay, callback));
    }

    private static IEnumerator DelayCoroutine(float delay, System.Action callback)
    {
        yield return new WaitForSeconds(delay);
        callback?.Invoke();
    }
}
