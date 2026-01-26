using System.Collections;
using UnityEngine;


public class FeedBack_ParticleEffect : Feedback
{

    [SerializeField]
    ParticleSystem targetParticleSystem;


    private void Awake()
    {
        this.duration = targetParticleSystem.main.duration;
    }
    public override void pause()
    {
        targetParticleSystem.Pause();
    }

    protected override void play_effect()
    {
        targetParticleSystem.Play();
    }
}
