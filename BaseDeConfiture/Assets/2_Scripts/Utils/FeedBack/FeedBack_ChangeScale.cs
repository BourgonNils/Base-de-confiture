using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Splines.Interpolators;



public class FeedBack_ChangeScale : Feedback
{

    [Header("Obligatoire")]
    [SerializeField] Transform target_transform;

    [Header("Propriétés")]
    [SerializeField] bool affectX = true;
    [SerializeField] bool affectY = true;

    [SerializeField] float target_scale = 1.1f;
    [SerializeField] bool boomerang =false;

    float _start_scale;
    
    public override void pause()
    {
        throw new System.NotImplementedException();
    }


    protected override void play_effect()
    {
        print("Play effect");
       //On récupère la scale initiale
        //ATTENTION ne fonctionne pas si AffectX et Affect Y sont vrais mais que les scales initiales des deux ne sont pas les mêmes
        _start_scale = (affectX )?  target_transform.transform.localScale.x : target_transform.transform.localScale.y;



       if (!boomerang)
        {
            StartCoroutine(changeScale(_start_scale, target_scale,this.duration));
        }
        else
        {
            //Aller
            StartCoroutine (changeScale(_start_scale, target_scale, this.duration/2,
                //Callback retour
                () => StartCoroutine(changeScale(target_scale, _start_scale, this.duration / 2))));
         
        }

    }

    private IEnumerator changeScale(float start_scale, float target_scale, float v_duration, System.Action callback = null)
    {
        print("Change scale" + start_scale + " to -> " + target_scale + "\n v_duration : " + v_duration);
        float time_elapsed = 0;
        float progression = 0;
       

        while (time_elapsed< v_duration)
        {
            progression = time_elapsed / v_duration;
            time_elapsed += Time.deltaTime;

            if (affectX)
                target_transform.localScale = new Vector3(Mathf.Lerp(start_scale, target_scale, progression), target_transform.localScale.y);


            if (affectY)
                target_transform.localScale = new Vector3(target_transform.localScale.x, Mathf.Lerp(start_scale, target_scale, progression));

            yield return null;
        }
        print("END change scale " + start_scale + " to -> " + target_scale);

        if (callback != null)
            callback?.Invoke();

    }


}
