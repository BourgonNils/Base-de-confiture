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
            Vector3 mousePos =  Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            this.transform.position = mousePos + offset;        
        }
    }

    void OnMouseDown()
    {
        isCatched = true;
    }

 
    void OnMouseUp()
    {
        isCatched = false;
    }

}
