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

        if (this.playOnAwake)
            this.play();
    }


    //Ne pas redefinir


    protected override void stop_effect()
    {
        sequence_to_play.Rewind();   
        sequence_to_play.Pause();
    }

    //Ne pas redefini
    protected override void play_effect()
    {

        float delay_to_use = (this.v_ignoreDelay == true) ? 0 : this.delay;
        int need_looping = (this.Loop) ? -1 : 0;

        sequence_to_play = DOTween.Sequence();
        sequence_to_play.Pause();
        sequence_to_play.PrependCallback(() => this.isPlaying = true);
        setTween_Sequence();
        sequence_to_play.PrependInterval(delay_to_use);
        sequence_to_play.SetLoops(need_looping);
        sequence_to_play.AppendCallback(() => this.isPlaying = false);

        sequence_to_play.Play();
    }


    //Unique methode a implémenter pour les feedback_dotween, en remplissant la sequence a avec des tweens. VOir exemple dans FeedBack_PunchScale
    protected abstract void setTween_Sequence();

    protected override void default_loop()
    {
        //Le loop ne fait rien ici, on gère les loops dans le play effect
    }
    private void OnDestroy()
    {
        sequence_to_play.Pause();
    }

}
