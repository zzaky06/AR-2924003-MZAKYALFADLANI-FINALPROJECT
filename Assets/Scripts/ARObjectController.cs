
using UnityEngine;

public class ARObjectController : MonoBehaviour
{
    [Header("Target AR")]
    public Transform targetObject;
    public Transform modelPivot;
    public string targetTag = "ARObject";

    [Header("Rotation")]
    public float rotateStep = 15f;

    [Header("Scale")]
    public float scaleFactor = 1.15f;
    public float minScaleMultiplier = 0.5f;
    public float maxScaleMultiplier = 10f;

    [Header("Optional Feedback")]
    public AudioSource audioSource;

    private Vector3 initialPivotScale;
    private bool scaleInitialized = false;

    void Start()
    {
        FindTargetIfNeeded();
    }

    public void FindTargetIfNeeded()
    {
        // Cari target AR.
        if (targetObject == null)
        {
            GameObject found =
                GameObject.FindGameObjectWithTag(targetTag);

            if (found != null)
            {
                targetObject = found.transform;

                Debug.Log(
                    "[AR Controller] Target ditemukan: " +
                    found.name
                );
            }
        }

        // Cari ModelPivot di dalam target.
        if (targetObject != null && modelPivot == null)
        {
            Transform foundPivot =
                targetObject.Find("ModelPivot");

            if (foundPivot != null)
            {
                modelPivot = foundPivot;

                Debug.Log(
                    "[AR Controller] ModelPivot ditemukan."
                );

                InitializeScale();
            }
        }
    }

    private void InitializeScale()
    {
        if (modelPivot == null || scaleInitialized)
            return;

        initialPivotScale = modelPivot.localScale;

        scaleInitialized = true;

        Debug.Log(
            "[AR Controller] Skala awal ModelPivot: " +
            initialPivotScale
        );
    }

    private bool TargetReady()
    {
        if (targetObject == null || modelPivot == null)
        {
            FindTargetIfNeeded();
        }

        if (targetObject == null)
        {
            Debug.LogWarning(
                "Target AR belum ditemukan. Scan marker terlebih dahulu."
            );

            return false;
        }

        if (modelPivot == null)
        {
            Debug.LogWarning(
                "ModelPivot belum ditemukan. Periksa struktur prefab."
            );

            return false;
        }

        InitializeScale();

        return scaleInitialized;
    }

    public void RotateLeft()
    {
        if (!TargetReady()) return;

        modelPivot.Rotate(
            0f,
            -rotateStep,
            0f,
            Space.Self
        );

        PlayFeedback();
    }

    public void RotateRight()
    {
        if (!TargetReady()) return;

        modelPivot.Rotate(
            0f,
            rotateStep,
            0f,
            Space.Self
        );

        PlayFeedback();
    }

    public void ScaleUp()
    {
        if (!TargetReady()) return;

        ApplyScale(scaleFactor);

        PlayFeedback();
    }

    public void ScaleDown()
    {
        if (!TargetReady()) return;

        ApplyScale(1f / scaleFactor);

        PlayFeedback();
    }

    private void ApplyScale(float factor)
    {
        float currentMultiplier =
            modelPivot.localScale.x / initialPivotScale.x;

        float newMultiplier = Mathf.Clamp(
            currentMultiplier * factor,
            minScaleMultiplier,
            maxScaleMultiplier
        );

        modelPivot.localScale =
            initialPivotScale * newMultiplier;

        Debug.Log(
            "[AR Controller] Scale multiplier: " +
            newMultiplier.ToString("F2") + "x"
        );
    }

    private void PlayFeedback()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}
