using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Splines.Interpolators;



public class FeedBack_ChangeScale : Feedback
{

    [Header("Obligatoire")]
    [SerializeField] Transform target_transform;

    [Header("Propriétés")]


    [SerializeField] Vector2 target_scale = Vector2.one;
    [SerializeField] bool boomerang =false;

    Vector2 _start_scale;
    Coroutine _myCoroutine;



    protected override void play_effect()
    {
       //On récupère la scale initiale
        //ATTENTION ne fonctionne pas si AffectX et Affect Y sont vrais mais que les scales initiales des deux ne sont pas les mêmes
        _start_scale =   target_transform.transform.localScale;



       if (!boomerang)
        {
            _myCoroutine = StartCoroutine(changeScale(_start_scale, target_scale,this.duration));
        }
        else
        {
            //Aller
            _myCoroutine = StartCoroutine(changeScale(_start_scale, target_scale, this.duration/2,
                //Callback retour
                () => _myCoroutine =  StartCoroutine(changeScale(target_scale, _start_scale, this.duration / 2))));
         
        }

    }

    protected override void stop_effect()
    {
        StopCoroutine(_myCoroutine);
        target_transform.localScale = _start_scale;
    }

    private IEnumerator changeScale(Vector2 start_scale, Vector2 target_scale, float v_duration, System.Action callback = null)
    {
        float time_elapsed = 0;
        float progression = 0;
       

        while (time_elapsed< v_duration)
        {
            progression = time_elapsed / v_duration;
            time_elapsed += Time.deltaTime;

            target_transform.localScale = Vector2.Lerp(start_scale, target_scale, progression)  ;
          
            yield return null;
        }

        if (callback != null)
            callback?.Invoke();

    }


}
