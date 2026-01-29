using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Feedback : MonoBehaviour
{
    [Header("Commun feedback")]

    //A modif dans l'inspecteur 
    [SerializeField]
    private bool loop = false;


    [SerializeField]
    [Range(0, 2)]
    protected float delay = 0.0f;

    [SerializeField]
    protected bool playOnAwake = false;

    [SerializeField]
    [Range(0, 2)]
    protected float duration= 0.0f;

    [SerializeField]
    protected bool force_restart = false;

    protected bool isPlaying;

    public bool Loop {
        
        get => loop;
        set  { 
            loop = value;
            if (this.isPlaying) 
                   stop(); 
        } 
    }

    protected virtual void Start()
    {
        if (duration == 0.0f)
            throw new System.Exception("Holala il faut mettre une duration");

        if (playOnAwake)
            this.play();
    }


    public virtual void play(bool ignoreDelay = false)
    {
        if (isPlaying)
        {
            if (force_restart)
            {
                this.stop();
                this.play(ignoreDelay);
            }
            else
                return;
        }
        if (delay > 0)
        {
            playWithDelay(this.delay);
            return;
        }
        isPlaying = true;
        play_effect();


        //Après la durée du feedback on passe isPlaying a false

        Delayer.DelayThenCall(this, duration, () =>
        {
            isPlaying = false;  
        });

        //Loop si besoin
        if (this.loop)
            this.default_loop();
    }

    public void playWithDelay(float v_delay)
    {
        Delayer.DelayThenCall(this, v_delay, () => play(true));
    }

    public void stop()
    {
        if (!isPlaying)
            return;
        isPlaying = false;
        stop_effect();
    }
    protected abstract void play_effect();

    protected abstract void stop_effect();

    public virtual void playThenCallBack(System.Action callback)
    {
        play();
        Delayer.DelayThenCall(this, duration, callback);

    }

        
    public float getDuration()
    {
        return this.duration;
    }

    public bool getIsPlaying()
    {
        return this.isPlaying;
    }


    [ContextMenu("Test Feedback")]
    void testFB()
    {
        this.play();
    }


    protected virtual void default_loop()
    {

        //On rajoute un délai pour eviter les embrouilles (pas très propre)
        Delayer.DelayThenCall(this, duration + 0.001f, () =>
        {
            this.play();
        });
    }

 
}
