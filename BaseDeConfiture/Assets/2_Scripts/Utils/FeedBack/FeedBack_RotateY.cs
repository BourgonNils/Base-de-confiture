using System.Collections;
using UnityEngine;
using DG.Tweening;
using Unity.Cinemachine;
using NUnit.Framework.Constraints;


public class FeedBack_Rotate2D : FeedBack_DoTween
{


    [SerializeField] bool firstResetRotation;

    [SerializeField] Transform targetTransform;
  
    [SerializeField][Range(0, 360)] int rotationZ = 0;
    public override void pause()
    {
        throw new System.NotImplementedException();
    }

    protected override void setTween_Sequence()
    {

        
         if (firstResetRotation)
            sequence_to_play.Append(targetTransform.DORotate(new Vector3(0, 0, 0), 0));

        sequence_to_play.Append(targetTransform.DORotate(new Vector3(0, 0, rotationZ), this.duration));
       
    }
}
