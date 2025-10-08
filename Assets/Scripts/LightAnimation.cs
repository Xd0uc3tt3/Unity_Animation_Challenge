using UnityEngine;

public class LightAnimation : MonoBehaviour
{
    private Light sunLight;

    private Color[] colors = { new Color(1.0f, 0.95f, 0.8f), new Color(1.0f, 0.6f, 0.3f), new Color(0.1f, 0.1f, 0.35f), new Color(1.0f, 0.7f, 0.4f) };

    private float[] intensities = { 1.2f, 0.7f, 0.2f, 0.8f };

    private float transitionDuration = 10f;
    private float timer = 0f;
    private int phase = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sunLight = GetComponent<Light>();
        sunLight.color = colors[0];
        sunLight.intensity = intensities[0];
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime / transitionDuration;

        if (timer > 1f)
        {
            timer = 0f;
            phase = (phase + 1) % colors.Length;
        }

        int nextPhase = (phase + 1) % colors.Length;

        sunLight.color = Color.Lerp(colors[phase], colors[nextPhase], timer);
        sunLight.intensity = Mathf.Lerp(intensities[phase], intensities[nextPhase], timer);
    }
}
