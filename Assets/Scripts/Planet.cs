using UnityEngine;

public class Planet : MonoBehaviour
{
    private Material mat;

    void OnEnable()
    {
        Sun.OnSolarEvent += ReactToSun;
        mat = GetComponent<Renderer>().material;
    }

    void OnDisable()
    {
        Sun.OnSolarEvent -= ReactToSun;
    }

    void ReactToSun()
    {
        Debug.Log(gameObject.name + " reaccionando al evento solar");

        Color emissionColor = Random.ColorHSV();

        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", emissionColor * 163f);
    }
}