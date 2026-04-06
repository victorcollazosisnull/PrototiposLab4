using UnityEngine;
using System;

public class OrbitCounter : MonoBehaviour
{
    public Transform center;
    public float speed = 10f;

    private float angle = 0f;
    public int laps = 0;

    public event Action OnLapCompleted;

    void Update()
    {
        float rotation = speed * Time.deltaTime;
        transform.RotateAround(center.position, Vector3.up, rotation);

        angle += rotation;

        if (angle >= 360f)
        {
            angle -= 360f;
            laps++;
            Debug.Log(gameObject.name + " completó una vuelta: " + laps);

            OnLapCompleted?.Invoke();
        }
    }
}