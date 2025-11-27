using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brick : MonoBehaviour
{
    public static EventHandler<OnAnyBrickDestroyedEventArgs> OnAnyBrickDestroyed;
    public class OnAnyBrickDestroyedEventArgs : EventArgs
    {
        public GameObject definitionToInstantiate;
    }

    [SerializeField] private GameObject definition;

    public void DestroyBrick()
    {
        OnAnyBrickDestroyed?.Invoke(this, new OnAnyBrickDestroyedEventArgs
        {
            definitionToInstantiate = definition
        });

        Destroy(gameObject);
    }
}
