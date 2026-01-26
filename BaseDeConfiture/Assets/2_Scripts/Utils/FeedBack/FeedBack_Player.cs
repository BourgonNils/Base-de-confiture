using System.Collections;
using System.Linq;
using UnityEngine;


public class FeedBack_Player : Feedback
{

    [SerializeField] bool play_one_after_another = false;
    [Header("A ne pas modif. Juste pour debugg ")]
    [SerializeField] Feedback[] feedbacks;

   
    public void Awake()
    {
        feedbacks = this.GetComponentsInChildren<Feedback>().Where(f => f != this).ToArray();

        this.duration =  feedbacks.Sum(static a => a.getDuration());
    }
    protected override void stop_effect()
    {
        foreach (Feedback f in feedbacks)
        {
            if(f.getIsPlaying())
                { f.stop(); }
        }
    }

    protected override void play_effect()
    {

        if (!play_one_after_another)
        {
            foreach (Feedback f in feedbacks)
            {
                f.play();
            }
        }
        else
        {
            StartCoroutine(play_with_wait());
        }

       
    }
    public IEnumerator play_with_wait()
    {

        foreach (Feedback f in feedbacks)
        {
            f.play();
            while (f.getIsPlaying())
            {
                yield return null ;
            }
        }
    }
    
}
