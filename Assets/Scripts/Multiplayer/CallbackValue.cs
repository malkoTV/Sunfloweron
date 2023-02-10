using System;

public class CallbackValue<T>
{
    private T cachedValue = default;
    public Action<T> onChanged;

    public CallbackValue() { }
    
    public CallbackValue(T cachedValue)
    {
        this.cachedValue = cachedValue;
    }

    public T Value
    {
        get => cachedValue;
        set
        {
            if (cachedValue!=null && cachedValue.Equals(value))
                return;
            cachedValue = value;
            onChanged?.Invoke(cachedValue);
        }
    }

    public void ForceSet(T value)
    {
        cachedValue = value;
        onChanged?.Invoke(cachedValue);
    }

    public void SetNoCallback(T value)
    {
        cachedValue = value;
    }
}
