using UnityEngine;

public class LightScript : MonoBehaviour
{
    public Light floorLight;
    public float minIntensity = 1;
    public float maxIntensity = 16;
    public float flickerspeed = 0.5f;

    private float random;

    // Update is called once per frame
    void Update()
    {
        random = Mathf.PerlinNoise(Time.time * flickerspeed, 0.0f);

        floorLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, random);

    }

    
}
