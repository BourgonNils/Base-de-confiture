using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickAndDrag : MonoBehaviour
{
    [SerializeField] Vector3 offset;
    bool isCatched = false;


    private void Update()
    {

        if (isCatched)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            this.transform.position = mousePos + offset;
        }
    }

    void OnMouseDown()
    {
        catch_object();
    }


    void OnMouseUp()
    {
        drop_object();
    }
    protected virtual void catch_object()
    {
        isCatched = true;

    }

    protected virtual void drop_object()
    {
        isCatched = false;
    }
}
