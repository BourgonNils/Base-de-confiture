using System.Collections;
using UnityEngine;
using DG.Tweening;

public class FeedBack_PunchScale : FeedBack_DoTween
{

    [SerializeField] Transform targetTransform;

    [SerializeField] float xPunch;

    [SerializeField] float yPunch;

    [SerializeField] int vibrato =10 ;

    [SerializeField] float elasticity = 0.1f;



    private void Awake()
    {
        if (targetTransform == null)
            throw new System.ArgumentNullException("il faut mettre un transform");
    }
    public override void pause()
    {
        throw new System.NotImplementedException();
    }


    protected override void setTween_Sequence() {
        
        sequence_to_play.Append(
            targetTransform.DOPunchScale(new Vector3(xPunch, yPunch), this.duration, this.vibrato, this.elasticity)
         );

    }
}
