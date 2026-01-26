using System.Collections;
using UnityEngine;

public static class ObservableFieldExtensions
{
    public static void Bind<T>(
        this ObservableField<T> observable,
        MonoBehaviour owner,
        System.Action<T, T> callback,
        bool invokeImmediately = true)
    {
        observable.OnValueChanged += callback;

        if (invokeImmediately)
            callback(default, observable.Value);

        owner.StartCoroutine(AutoUnbindRoutine(
            observable,
            owner,
            callback
        ));
    }

    private static IEnumerator AutoUnbindRoutine<T>(
        ObservableField<T> observable,
        MonoBehaviour owner,
        System.Action<T, T> callback)
    {
        // attend que l'objet soit désactivé ou détruit
        while (owner != null && owner.isActiveAndEnabled)
            yield return null;

        observable.OnValueChanged -= callback;
    }
}