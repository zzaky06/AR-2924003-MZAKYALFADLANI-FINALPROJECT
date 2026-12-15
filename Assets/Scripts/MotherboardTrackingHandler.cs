
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

[RequireComponent(typeof(ARTrackedImageManager))]
public class MotherboardTrackingHandler : MonoBehaviour
{
    public TMP_Text statusText;

    private ARTrackedImageManager manager;

    void Awake()
    {
        manager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        manager.trackablesChanged.AddListener(OnChanged);
    }

    void OnDisable()
    {
        manager.trackablesChanged.RemoveListener(OnChanged);
    }

    void OnChanged(
        ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var img in args.added)
            Apply(img);

        foreach (var img in args.updated)
            Apply(img);
    }

    void Apply(ARTrackedImage img)
    {
        bool tracked =
            img.trackingState == TrackingState.Tracking;

        // Sembunyikan atau tampilkan model.
        for (int i = 0; i < img.transform.childCount; i++)
        {
            img.transform.GetChild(i).gameObject
                .SetActive(tracked);
        }

        if (statusText != null)
        {
            statusText.text = tracked
                ? "Marker: TRACKED"
                : "Marker: LOST - arahkan kamera ke marker";
        }

        Debug.Log(
            $"[Tracking] {img.referenceImage.name} -> " +
            $"{(tracked ? "FOUND/RECOVER" : "LOST")} | " +
            $"instance: {manager.trackables.count}"
        );
    }
}
