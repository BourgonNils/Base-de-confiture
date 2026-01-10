using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bol : MonoBehaviour
{
    [SerializeField]
    ParticleSystem feedBackEtoile;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("1");
        if (collision.gameObject.tag == "Carotte")
        {
            Destroy(collision.gameObject);

            feedBackEtoile.Play();



            //StartCoroutine(Delayer.DelayThenCall(this, 1f, () => { Debug.Log("Ceci s'affiche après 2 secondes !"); }
            //));

            Delayer.DelayThenCall(this, 2f, () => GameManager.Instance.winLevel());
            Delayer.DelayThenCall(this, 2f, () => print("test 22"));
            Delayer.DelayThenCall(this, 1.2f, () => print("test 1.2"));


        }
        else
        {
            Debug.Log(collision.gameObject.tag);
        }
          
        }
}
