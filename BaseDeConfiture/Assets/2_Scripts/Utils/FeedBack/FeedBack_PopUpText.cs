using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class FeedBack_PopUpText : Feedback
{

    [Header("Obligatoire")]
    // Mettre un TextMeshPro invisible ou desactivé ou un prefab
    [SerializeField] private TextMeshPro referenceText;
    [SerializeField] string text_to_print;

    [Header("Propriétés")]
    [SerializeField] private float moveYspeed = 2f;




    Vector3 position_to_spawn;
    TextMeshPro floatingText;
    Coroutine _myCoroutine;

    private void Awake()
    {
        //La position de spawn va être la position du gameobject feedBack. A modif si besoin
        position_to_spawn = this.transform.position;

        if (referenceText == null)
            throw new System.Exception("Ehla il faut mettre un popup de référence. (TextMeshPro invisible ou desactivé ou un prefab");


    }

 


    protected override void play_effect()
    {
        Utils.safeDestroy(floatingText);

        floatingText =
            Instantiate(referenceText, position_to_spawn, Quaternion.identity, referenceText.transform.parent);

        floatingText.gameObject.SetActive(true);

        // Sinon on utilise le texte du modèle par défaut
        if (text_to_print != null)
            floatingText.text = text_to_print;
        else
            print("on utilise le texte du modèle par défaut");

        _myCoroutine = StartCoroutine(AnimateFloatingText());
    }

    private IEnumerator AnimateFloatingText()
    {
        float elapsed = 0f;

        Vector3 startPos = floatingText.transform.position;

        Color startColor = floatingText.color;


        while (elapsed < this.duration && floatingText!= null)
        {
            elapsed += Time.deltaTime;
            //Compris entre 0 et 1. 0 = départ, 1 = texte disparu
            float progression = elapsed / this.duration;

            // Flottement
            floatingText.transform.position += new Vector3(0, moveYspeed) * Time.deltaTime;

            //Disparition
            floatingText.color = new Color(startColor.r, startColor.g, startColor.b, 1f - progression);

            yield return null;
        }
        Utils.safeDestroy(floatingText);
    }

    protected override void stop_effect()
    {
        print("Stop effect popup text ");
        StopCoroutine(_myCoroutine);
        Utils.safeDestroy(floatingText);
    }

    public void set_text(string new_text)
    {
        text_to_print = new_text;
    }
}
