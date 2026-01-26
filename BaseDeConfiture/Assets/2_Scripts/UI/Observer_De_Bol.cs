using System.Collections;
using TMPro;
using UnityEngine;


//Pour l'exemple, a refaire au besoin.
public class Observer_De_Bol: MonoBehaviour
{

    [SerializeField] TextMeshProUGUI printed_text;

    [SerializeField] Bol bol_observe;

    // Use this for initialization
    void Start()
    {
        if(printed_text is null || bol_observe is null)
            throw new System.ArgumentNullException("Faut mettre un label TMP et un ");

        bol_observe.nb_carotte_dedans.Bind(this,on_valueCarrote_change);

        printed_text.text = "0/" + bol_observe.get_nb_carotte_to_win();
    }

    void on_valueCarrote_change(int old_value, int new_value)
    {
        printed_text.text = new_value +"/"+ bol_observe.get_nb_carotte_to_win();
    }
}
