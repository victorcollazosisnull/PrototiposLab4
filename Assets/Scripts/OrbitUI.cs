using TMPro;
using UnityEngine;

public class OrbitUI : MonoBehaviour
{
    public OrbitCounter sun;
    public OrbitCounter earth;
    public OrbitCounter moon;

    public TMP_Text text;

    void Update()
    {
        text.text =
            "Sun Orbits: " + sun.laps + "\n" +
            "Earth Orbits: " + earth.laps + "\n" +
            "Moon Orbits: " + moon.laps;
    }
}