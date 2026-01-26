using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bol : MonoBehaviour
{
    [SerializeField]
    Feedback FB_depose_carotte;

    public ObservableField<int> nb_carotte_dedans = new ObservableField<int>(0);

    [SerializeField] protected int nb_carotte_to_win = 2;
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Carotte")
        {
            Destroy(collision.gameObject);
            //On met à jour la valeur observée
            nb_carotte_dedans.Value +=1 ;

            //Feedback
            FB_depose_carotte.play();
           


            if (nb_carotte_dedans.Value >= nb_carotte_to_win)
            {
                // On passe au niveau suivant
                Delayer.DelayThenCall(this, 2f, () => SceneManager.Instance.LoadNextScene());
            }
        }  
    }

    public int get_nb_carotte_to_win()
    {
        return nb_carotte_to_win;
    }
}
