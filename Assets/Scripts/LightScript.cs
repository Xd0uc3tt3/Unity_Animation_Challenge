using UnityEngine;

public class LightScript : MonoBehaviour
{
    public Light directionalLight;
    public float cycleSpeed = 1;

    // Update is called once per frame
    void Update()
    {
        float hue = Mathf.Repeat(Time.time * cycleSpeed * 0.1f, 1f);
        Color newColor = Color.HSVToRGB(hue, 1f, 1f);
        directionalLight.color = newColor;

    }

    
}
