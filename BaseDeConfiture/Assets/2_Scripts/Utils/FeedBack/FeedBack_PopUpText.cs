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


    private void Awake()
    {
        //La position de spawn va être la position du gameobject feedBack. A modif si besoin
        position_to_spawn = this.transform.position;

        if (referenceText == null)
            throw new System.Exception("Ehla il faut mettre un popup de référence. (TextMeshPro invisible ou desactivé ou un prefab");


    }

    public override void pause()
    {
        throw new System.NotImplementedException();
    }


    protected override void play_effect()
    {

       
      

        TextMeshPro floatingText =
            Instantiate(referenceText, this.transform.position, Quaternion.identity, referenceText.transform.parent);

        floatingText.gameObject.SetActive(true);

        // Sinon on utilise le texte du modèle par défaut
        if (text_to_print != null)
            floatingText.text = text_to_print;
        else
            print("on utilise le texte du modèle par défaut");

            StartCoroutine(AnimateFloatingText(floatingText));
    }

    private IEnumerator AnimateFloatingText(TextMeshPro text)
    {
        float elapsed = 0f;

        Vector3 startPos = text.transform.position;

        Color startColor = text.color;

        while (elapsed < this.duration)
        {
            elapsed += Time.deltaTime;
            //Compris entre 0 et 1. 0 = départ, 1 = texte disparu
            float progression = elapsed / this.duration;

            // Flottement
            text.transform.position += new Vector3(0, moveYspeed) * Time.deltaTime;

            
            //Disparition
            text.color = new Color(startColor.r, startColor.g, startColor.b, 1f - progression);

            yield return null;
        }

        Destroy(text.gameObject);
    }

    public void set_text(string new_text)
    {
        text_to_print = new_text;
    }
}
