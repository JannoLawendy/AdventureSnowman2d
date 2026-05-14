using UnityEngine;

// Attach to a child GameObject under Purly that has a ParticleSystem.
// The particle system should use the water_splash sprite as texture.
// PurlyMovement.cs already calls waterSplashParticle.Play() on landing —
// wire up that reference to this object's ParticleSystem in the Inspector.
[RequireComponent(typeof(ParticleSystem))]
public class WaterSplashController : MonoBehaviour
{
    private ParticleSystem splash;

    void Awake()
    {
        splash = GetComponent<ParticleSystem>();
        ConfigureSplash();

        // Do not play on start — triggered by PurlyMovement on ground collision
        splash.Stop();
    }

    void ConfigureSplash()
    {
        var main = splash.main;
        main.startLifetime = 0.5f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.1f, 0.25f);
        main.startColor = new Color(0.5f, 0.8f, 1f, 0.85f);
        main.loop = false;
        main.playOnAwake = false;
        main.maxParticles = 20;

        // Burst: emit 12 particles at once on Play()
        var emission = splash.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] {
            new ParticleSystem.Burst(0f, 12)
        });

        // Cone shape pointing upward/sideways
        var shape = splash.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 60f;
        shape.radius = 0.2f;

        // Gravity pulls particles back down
        main.gravityModifier = 1f;
    }
}
