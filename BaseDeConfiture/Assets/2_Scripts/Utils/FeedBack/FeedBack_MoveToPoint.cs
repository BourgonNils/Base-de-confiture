using System.Collections;
using UnityEngine;


public class FeebBack_MoveToPoint : Feedback
{


    [SerializeField] Transform object_to_move;
    [SerializeField] Transform target_position;

    Vector3 _initial_position;
    float _timer;
  
    protected override void stop_effect()
    {
       
        object_to_move.transform.position = _initial_position;
    }

    protected override void play_effect()
    {
        _initial_position = object_to_move.transform.position;
        _timer = 0;
    }

    public void Update()
    {
        if (this.getIsPlaying())
        {

            _timer += Time.deltaTime;
            float percent_progression =  _timer/ this.duration;
            object_to_move.position = Vector3.Lerp(_initial_position, target_position.position, percent_progression);
            
        }
       
    }
}
