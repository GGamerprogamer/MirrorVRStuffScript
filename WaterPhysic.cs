using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public class WaterPhysic : MonoBehaviour
{
    [Header("Script by GGameralt")]

    [Header("Water Surface Reference")]
    [Tooltip("Assign the HDRP Water Surface to interact with. If left empty, the script will search for one in the scene.")]
    public WaterSurface waterSurface;

    [Header("Buoyancy Settings")]
    [Tooltip("Upward force applied when submerged.")]
    public float buoyancyForce = 10f;
    [Tooltip("Depth below the water surface at which full buoyancy is applied.")]
    public float submergeDepth = 1f;
    [Tooltip("Extra gravity multiplier applied when above the water surface.")]
    public float aboveWaterGravity = 1f;

    [Header("Drag Settings")]
    [Tooltip("Drag applied to the Rigidbody while in water.")]
    public float waterDrag = 3f;
    [Tooltip("Angular drag applied to the Rigidbody while in water.")]
    public float waterAngularDrag = 1.5f;

    [Header("Multi-Point Sampling")]
    [Tooltip("Local-space offsets used as buoyancy sample points. If empty, only the object center is used.")]
    public Vector3[] samplePoints = new Vector3[]
    {
        new Vector3(0f, 0f, 0f),
        new Vector3(0.5f, 0f, 0f),
        new Vector3(-0.5f, 0f, 0f),
        new Vector3(0f, 0f, 0.5f),
        new Vector3(0f, 0f, -0.5f)
    };

    [Header("Water Query Settings")]
    [Tooltip("Maximum error for the water surface projection.")]
    public float searchError = 0.01f;
    [Tooltip("Maximum iterations for the water surface projection.")]
    public int searchMaxIterations = 8;

    [Header("Current / Flow")]
    [Tooltip("Multiplier for the water surface current force applied to this object.")]
    public float currentForceMultiplier = 1f;

    [Header("Visual Feedback")]
    [Tooltip("Optional particle system to play on water entry.")]
    public ParticleSystem splashEffect;
    [Tooltip("Optional particle system that plays while the object is submerged.")]
    public ParticleSystem underwaterBubbles;

    private Rigidbody rb;
    private float defaultDrag;
    private float defaultAngularDrag;
    private bool isSubmerged;
    private bool wasSubmergedLastFrame;
    private float submersionRatio;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogWarning("WaterPhysic: No Rigidbody found. Adding one.");
            rb = gameObject.AddComponent<Rigidbody>();
        }

        defaultDrag = rb.drag;
        defaultAngularDrag = rb.angularDrag;

        if (waterSurface == null)
        {
            waterSurface = FindObjectOfType<WaterSurface>();
            if (waterSurface == null)
            {
                Debug.LogError("WaterPhysic: No WaterSurface found in the scene. Assign one in the Inspector.");
            }
        }
    }

    void FixedUpdate()
    {
        if (waterSurface == null || rb == null)
            return;

        wasSubmergedLastFrame = isSubmerged;

        float totalSubmersion = 0f;
        int validSamples = 0;
        Vector3 totalCurrentForce = Vector3.zero;

        for (int i = 0; i < samplePoints.Length; i++)
        {
            Vector3 worldPoint = transform.TransformPoint(samplePoints[i]);

            if (TryGetWaterInfo(worldPoint, out float waterHeight, out Vector3 currentDir))
            {
                float depth = waterHeight - worldPoint.y;
                float pointSubmersion = Mathf.Clamp01(depth / submergeDepth);
                totalSubmersion += pointSubmersion;
                validSamples++;

                if (depth > 0f)
                {
                    Vector3 force = Vector3.up * buoyancyForce * pointSubmersion / samplePoints.Length;
                    rb.AddForceAtPosition(force, worldPoint, ForceMode.Acceleration);

                    totalCurrentForce += currentDir * currentForceMultiplier * pointSubmersion;
                }
            }
        }

        if (validSamples > 0)
        {
            submersionRatio = totalSubmersion / validSamples;
        }
        else
        {
            submersionRatio = 0f;
        }

        isSubmerged = submersionRatio > 0.01f;

        if (isSubmerged)
        {
            rb.drag = Mathf.Lerp(defaultDrag, waterDrag, submersionRatio);
            rb.angularDrag = Mathf.Lerp(defaultAngularDrag, waterAngularDrag, submersionRatio);

            if (totalCurrentForce.sqrMagnitude > 0.001f)
            {
                rb.AddForce(totalCurrentForce / samplePoints.Length, ForceMode.Acceleration);
            }
        }
        else
        {
            rb.drag = defaultDrag;
            rb.angularDrag = defaultAngularDrag;

            if (aboveWaterGravity != 1f)
            {
                rb.AddForce(Physics.gravity * (aboveWaterGravity - 1f), ForceMode.Acceleration);
            }
        }

        HandleEffects();
    }

    private bool TryGetWaterInfo(Vector3 worldPosition, out float waterHeight, out Vector3 currentDirection)
    {
        waterHeight = 0f;
        currentDirection = Vector3.zero;

        WaterSearchParameters searchParameters = new WaterSearchParameters();
        searchParameters.startPositionWS = worldPosition + Vector3.up * 50f;
        searchParameters.targetPositionWS = worldPosition;
        searchParameters.error = searchError;
        searchParameters.maxIterations = searchMaxIterations;

        WaterSearchResult searchResult = new WaterSearchResult();

        if (waterSurface.ProjectPointOnWaterSurface(searchParameters, out searchResult))
        {
            waterHeight = searchResult.projectedPositionWS.y;
            currentDirection = searchResult.currentDirectionWS;
            return true;
        }

        return false;
    }

    private void HandleEffects()
    {
        if (isSubmerged && !wasSubmergedLastFrame)
        {
            if (splashEffect != null)
            {
                splashEffect.transform.position = transform.position;
                splashEffect.Play();
            }
        }

        if (!isSubmerged && wasSubmergedLastFrame)
        {
            if (splashEffect != null)
            {
                splashEffect.transform.position = transform.position;
                splashEffect.Play();
            }
        }

        if (underwaterBubbles != null)
        {
            if (isSubmerged && !underwaterBubbles.isPlaying)
            {
                underwaterBubbles.Play();
            }
            else if (!isSubmerged && underwaterBubbles.isPlaying)
            {
                underwaterBubbles.Stop();
            }
        }
    }

    public bool IsSubmerged()
    {
        return isSubmerged;
    }

    public float GetSubmersionRatio()
    {
        return submersionRatio;
    }
}
