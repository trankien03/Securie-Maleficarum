using UnityEngine;

// Shared by the managers that every scene has exactly one of.
// If a second one appears, the newest one takes over.
public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    public static T instance { get; private set; }

    protected virtual void Awake()
    {
        if (instance != null && instance != this)
            Destroy(instance.gameObject);

        instance = (T)this;
    }
}
