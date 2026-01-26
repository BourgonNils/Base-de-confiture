using UnityEngine;
using UnityEngine.Events;

public class OnClickCaller : MonoBehaviour
{

    [Header("Fonction appelée au clic")]
    public UnityEvent onClick;

    private void OnMouseDown()
    {
        onClick?.Invoke();
    }

}
