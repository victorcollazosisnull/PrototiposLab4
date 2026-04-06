using UnityEngine;
using System;

public class Sun : MonoBehaviour
{
    public static event Action OnSolarEvent;
    private Material mat;

    void Start()
    {
        mat = GetComponent<Renderer>().material;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            EmitEvent();
        }
    }

    void EmitEvent()
    {
        Debug.Log("Evento solar emitido!");
        OnSolarEvent?.Invoke();
    }
}