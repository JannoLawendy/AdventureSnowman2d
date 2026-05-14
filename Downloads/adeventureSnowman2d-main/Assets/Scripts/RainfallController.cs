using UnityEngine;

// Attach to a GameObject with a ParticleSystem component in the gameplay scene.
// Configure the ParticleSystem in Unity Inspector using the settings below as a guide,
// or let this script auto-configure it at runtime.
[RequireComponent(typeof(ParticleSystem))]
public class RainfallController : MonoBehaviour
{
    [SerializeField] private Sprite rainDropSprite;

    private ParticleSystem rain;

    void Awake()
    {
        rain = GetComponent<ParticleSystem>();
        ConfigureRain();
    }

    void ConfigureRain()
    {
        // Main module — medium speed rain
        var main = rain.main;
        main.startLifetime = 2.5f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(6f, 9f);     // medium fall speed
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.12f);
        main.startColor = new Color(0.5f, 0.75f, 1f, 0.7f);           // light blue, semi-transparent
        main.gravityModifier = 0.5f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 300;

        // Emission — medium rainfall frequency
        var emission = rain.emission;
        emission.rateOverTime = 80f;

        // Shape — wide horizontal band across the top of the screen
        var shape = rain.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(25f, 0.1f, 1f);

        // Position the emitter above the visible play area
        transform.position = new Vector3(0f, 8f, 0f);

        // Velocity over lifetime — slight diagonal angle for realism
        var vel = rain.velocityOverLifetime;
        vel.enabled = true;
        vel.x = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);

        rain.Play();
    }
}
