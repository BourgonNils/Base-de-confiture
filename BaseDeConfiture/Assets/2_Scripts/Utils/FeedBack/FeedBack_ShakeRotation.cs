using DG.Tweening;
using System.Collections;
using UnityEngine;


public class FeedBack_ShakeRotation : FeedBack_DoTween
{

    [SerializeField] Transform targetTransform;
    [SerializeField] float strenght = 50;
    [SerializeField] int vibrato = 5;

    Quaternion baseRotation;
    private void Awake()
    {
        baseRotation = transform.rotation;
    }
    protected override void setTween_Sequence()
    {
        sequence_to_play.Append(
           targetTransform.DOShakeRotation(
               this.getDuration(), new Vector3(0, 0, strenght), vibrato, 90)
        );
        sequence_to_play.AppendCallback(() => targetTransform.rotation = baseRotation);
    }


}
