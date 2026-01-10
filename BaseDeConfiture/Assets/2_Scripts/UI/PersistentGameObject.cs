using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PersistentGameObject : Singleton<PersistentGameObject>
{
    protected override void Awake()
    {
        base.Awake();

        if (PersistentGameObject.Instance != this)
            return;
        if (transform.parent != null)
        {
            // Déplace le GameObject à la racine de la scène
            transform.SetParent(null, true);
            Debug.Log(gameObject.name + " a été déplacé à la racine de la scène.");
        }

        DontDestroyOnLoad(this.gameObject);
    }
}
