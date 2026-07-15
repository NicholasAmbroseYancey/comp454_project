using UnityEngine;

// Attach this to your Directional Light GameObject.
// Rotates the light to simulate a day-night cycle, and adjusts fog density
// and ambient light intensity to darken the scene at "night".
//
// Setup:
// 1. Attach this script to your Directional Light.
// 2. Make sure Window > Rendering > Lighting > Environment has Fog enabled
//    if you want the fog darkening effect (Scene Settings > Fog checkbox).
// 3. Adjust Day Length below to control how fast time passes (in seconds
//    for one full 24-hour cycle). Default 120 = full day/night every 2 minutes,
//    good for demoing quickly.
public class DayNightCycle : MonoBehaviour
{
    [Header("Cycle Settings")]
    [Tooltip("Real-world seconds for one full 24-hour in-game cycle")]
    public float dayLengthSeconds = 120f;
    [Tooltip("Start time of day, 0 = midnight, 0.5 = noon, 1 = midnight again")]
    [Range(0f, 1f)]
    public float startTimeOfDay = 0.25f; // start at sunrise

    [Header("Light Settings")]
    public Gradient lightColorOverDay; // set keyframes in Inspector: night=dark blue, day=white/yellow
    public AnimationCurve lightIntensityOverDay = AnimationCurve.EaseInOut(0, 0.1f, 1, 1.2f);

    [Header("Fog Settings")]
    public bool controlFog = true;
    public AnimationCurve fogDensityOverDay = AnimationCurve.EaseInOut(0, 0.04f, 1, 0.01f);
    public Gradient fogColorOverDay;

    [Header("Ambient Light")]
    public AnimationCurve ambientIntensityOverDay = AnimationCurve.EaseInOut(0, 0.2f, 1, 1f);

    private Light sun;
    private float timeOfDay; // 0-1, where 0.5 = noon

    void Awake()
    {
        sun = GetComponent<Light>();
        timeOfDay = startTimeOfDay;

        // Sensible defaults if the gradients weren't set up in the Inspector
        if (lightColorOverDay == null || lightColorOverDay.colorKeys.Length == 0)
            lightColorOverDay = DefaultLightGradient();
        if (fogColorOverDay == null || fogColorOverDay.colorKeys.Length == 0)
            fogColorOverDay = DefaultFogGradient();

        RenderSettings.fog = controlFog;
    }

    void Update()
    {
        // Advance time
        timeOfDay += Time.deltaTime / dayLengthSeconds;
        if (timeOfDay >= 1f) timeOfDay -= 1f;

        ApplyTimeOfDay();
    }

    private void ApplyTimeOfDay()
    {
        // Rotate sun: 0 = midnight (light pointing up, i.e. sun below horizon),
        // 0.25 = sunrise, 0.5 = noon, 0.75 = sunset
        float sunAngle = (timeOfDay * 360f) - 90f;
        transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);

        // Color/intensity
        sun.color = lightColorOverDay.Evaluate(timeOfDay);
        sun.intensity = lightIntensityOverDay.Evaluate(timeOfDay);

        // Ambient light
        RenderSettings.ambientIntensity = ambientIntensityOverDay.Evaluate(timeOfDay);

        // Fog
        if (controlFog)
        {
            RenderSettings.fogDensity = fogDensityOverDay.Evaluate(timeOfDay);
            RenderSettings.fogColor = fogColorOverDay.Evaluate(timeOfDay);
        }
    }

    private Gradient DefaultLightGradient()
    {
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.1f, 0.1f, 0.25f), 0f),   // midnight - dark blue
                new GradientColorKey(new Color(1f, 0.7f, 0.4f), 0.25f),   // sunrise - orange
                new GradientColorKey(new Color(1f, 0.95f, 0.85f), 0.5f),  // noon - white
                new GradientColorKey(new Color(1f, 0.5f, 0.3f), 0.75f),   // sunset - orange/red
                new GradientColorKey(new Color(0.1f, 0.1f, 0.25f), 1f)    // midnight
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) }
        );
        return g;
    }

    private Gradient DefaultFogGradient()
    {
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(new Color(0.02f, 0.02f, 0.08f), 0f),
                new GradientColorKey(new Color(0.7f, 0.75f, 0.8f), 0.5f),
                new GradientColorKey(new Color(0.02f, 0.02f, 0.08f), 1f)
            },
            new GradientAlphaKey[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) }
        );
        return g;
    }
}