using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    public float minIntensity = 2.5f;   // Minimum light intensity
    public float maxIntensity = 3.5f;   // Maximum light intensity
    public float flickerSpeed = 5f;   // How fast the light flickers

    private Light spotLight;

    void Start()
    {
        spotLight = GetComponent<Light>();
    }

    void Update()
    {
        // Random flicker between min and max intensity
        spotLight.intensity = Mathf.Lerp(spotLight.intensity,
                                         Random.Range(minIntensity, maxIntensity),
                                         flickerSpeed);
    }
}
