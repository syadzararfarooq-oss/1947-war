using System;
using UnityEngine;

/// <summary>
/// Lightweight construction lifecycle for a placed building.
/// Call BeginConstruction after placement and configure the completion objects
/// (for example, finished-building visuals and colliders) in the Inspector.
/// </summary>
[DisallowMultipleComponent]
public sealed class BuildingConstruction : MonoBehaviour
{
    [Header("Construction")]
    [SerializeField, Min(0.1f)] private float constructionDuration = 8f;
    [SerializeField] private bool beginOnStart = true;

    [Header("Visual state")]
    [SerializeField] private GameObject[] completedOnlyObjects;
    [SerializeField] private GameObject[] siteOnlyObjects;

    public float Progress01 { get; private set; }
    public bool IsBuilding { get; private set; }
    public bool IsComplete { get; private set; }

    public event Action<float> ProgressChanged;
    public event Action ConstructionCompleted;

    private float elapsed;

    private void Start()
    {
        ApplyVisualState(false);
        if (beginOnStart) BeginConstruction();
    }

    private void Update()
    {
        if (!IsBuilding || IsComplete) return;

        elapsed = Mathf.Min(constructionDuration, elapsed + Time.deltaTime);
        Progress01 = Mathf.Clamp01(elapsed / constructionDuration);
        ProgressChanged?.Invoke(Progress01);

        if (elapsed >= constructionDuration)
            CompleteConstruction();
    }

    public void BeginConstruction()
    {
        if (IsComplete) return;
        IsBuilding = true;
        ApplyVisualState(false);
    }

    public void SetPaused(bool paused)
    {
        if (IsComplete) return;
        IsBuilding = !paused;
    }

    public void CancelConstruction()
    {
        if (IsComplete) return;
        IsBuilding = false;
        elapsed = 0f;
        Progress01 = 0f;
        ProgressChanged?.Invoke(Progress01);
        ApplyVisualState(false);
    }

    private void CompleteConstruction()
    {
        IsBuilding = false;
        IsComplete = true;
        Progress01 = 1f;
        ProgressChanged?.Invoke(Progress01);
        ApplyVisualState(true);
        ConstructionCompleted?.Invoke();
    }

    private void ApplyVisualState(bool completed)
    {
        SetObjects(completedOnlyObjects, completed);
        SetObjects(siteOnlyObjects, !completed);
    }

    private static void SetObjects(GameObject[] objects, bool active)
    {
        if (objects == null) return;
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null) objects[i].SetActive(active);
        }
    }
}
