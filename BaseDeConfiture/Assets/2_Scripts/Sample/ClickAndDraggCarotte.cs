using UnityEngine;

public class ClickAndDraggCarotte : ClickAndDrag
{
    [Header("Feedbacks")]
    [SerializeField] Feedback fb_on_catch;
    [SerializeField] Feedback fb_catched_loop;

    protected override void catch_object()
    {
        base.catch_object();

        //FB
        fb_on_catch.play();
        if (fb_catched_loop != null)
        {
            fb_catched_loop.Loop = true;
            fb_catched_loop.play();
        }
    }
    protected override void drop_object()
    {
        base.drop_object();

        //FB
        if (fb_catched_loop != null)
        {
            fb_catched_loop.Loop = false;
            fb_catched_loop.stop();
        }
           
    }
}
