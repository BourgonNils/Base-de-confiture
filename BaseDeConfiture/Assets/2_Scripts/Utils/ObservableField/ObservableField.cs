using UnityEngine;
using System;

[Serializable]
public class ObservableField<T>
{
    [SerializeField]
    private T value;
    //Event lancé en cas de modif
    public event Action<T, T> OnValueChanged;


    
    public T Value
    {
        get => value;
        set
        {
            if (Equals(this.value, value))
                return;

            T oldValue = this.value;
            this.value = value;
            OnValueChanged?.Invoke(oldValue, this.value);
        }
    }

    public ObservableField(T initialValue = default)
    {
        value = initialValue;
    }
}