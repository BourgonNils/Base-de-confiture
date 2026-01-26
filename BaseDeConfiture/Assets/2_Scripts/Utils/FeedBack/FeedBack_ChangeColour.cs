using System.Collections;
using Unity.Properties;
using UnityEngine;
using DG.Tweening;

public class FeedBack_ChangeColour : FeedBack_DoTween
{

    [SerializeField]
    Color _targetColor ;


    [SerializeField]
    SpriteRenderer target_sprite;


    public override void pause()
    {
        throw new System.NotImplementedException();
    }


    protected override void setTween_Sequence()
    {
        sequence_to_play.Append( target_sprite.DOColor(_targetColor, this.duration));

    }

    //Getter+Setter pour la targetColor
    public Color TargetColor
    {
        get => _targetColor;
        set => _targetColor = value;
    }
}
