using UnityEngine;

// Lets fixed points in the level twinkle, like the hanging stars of the Star Fall Forest.
// One particle system draws all of them and only the points near the camera cost anything
public class GlowPoints : MonoBehaviour
{
    [SerializeField] private ParticleSystem glow;
    [SerializeField] private Vector2[] points;
    [SerializeField] private float timeBetweenGlows = 1.8f;
    [SerializeField] private float visibleDistance = 18;

    private float[] nextGlowTime;
    private Transform cameraTransform;

    private void Start()
    {
        cameraTransform = Camera.main.transform;
        nextGlowTime = new float[points.Length];

        for (int i = 0; i < points.Length; i++)
            nextGlowTime[i] = Time.time + Random.Range(0, timeBetweenGlows);
    }

    private void Update()
    {
        float cameraX = cameraTransform.position.x;

        for (int i = 0; i < points.Length; i++)
        {
            if (Time.time < nextGlowTime[i] || Mathf.Abs(points[i].x - cameraX) > visibleDistance)
                continue;

            glow.Emit(new ParticleSystem.EmitParams { position = points[i] }, 1);
            nextGlowTime[i] = Time.time + timeBetweenGlows * Random.Range(.7f, 1.3f);
        }
    }
}
