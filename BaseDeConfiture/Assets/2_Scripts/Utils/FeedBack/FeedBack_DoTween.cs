using DG.Tweening;
using System.Collections;
using UnityEngine;


public abstract class FeedBack_DoTween : Feedback
{


    protected Sequence sequence_to_play ;

    //Pas très propre a refaire 
    bool v_ignoreDelay = false;

    protected override void Start()
    {
        if (duration == 0.0f)
            throw new System.Exception("Holala il faut mettre une duration");

       
        sequence_to_play = DOTween.Sequence();
        sequence_to_play.Pause();
        setTween_Sequence();
        if (this.playOnAwake)
            this.play();
    }


    //Ne pas redefinir
    public override void play(bool ignoreDelay = false)
    {


        print("Play FB dotween");
        this.v_ignoreDelay = ignoreDelay;
        play_effect();
    }

    protected override void stop_effect()
    {
        sequence_to_play.Rewind();   
        sequence_to_play.Pause();
    }

    //Ne pas redefini
    protected override void play_effect()
    {
        print("Play effect FB dotween");

        float delay_to_use = (this.v_ignoreDelay == true) ? 0 : this.delay;
        int need_looping = (this.loop) ? -1 : 0;

        sequence_to_play = DOTween.Sequence();
        sequence_to_play.Pause();
        setTween_Sequence();
        sequence_to_play.PrependInterval(delay_to_use);
        sequence_to_play.SetLoops(need_looping);
        sequence_to_play.Play();
    }


    //Unique methode a implémenter pour les feedback_dotween, en remplissant la sequence a avec des tweens. VOir exemple dans FeedBack_PunchScale
    protected abstract void setTween_Sequence();
}
