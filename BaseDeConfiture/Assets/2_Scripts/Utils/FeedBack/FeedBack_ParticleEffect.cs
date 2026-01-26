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
    protected override void stop_effect()
    {
        targetParticleSystem.Stop();
    }

    protected override void play_effect()
    {
        targetParticleSystem.Play();
    }
}
