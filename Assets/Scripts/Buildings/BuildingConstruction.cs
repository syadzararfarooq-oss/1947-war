using System;
using UnityEngine;
using War1947.SaveSystem;

/// <summary>Construction lifecycle with pause, cancel, completion and save/restore support.</summary>
[DisallowMultipleComponent]
public sealed class BuildingConstruction : MonoBehaviour, IGameSaveParticipant
{
    [Serializable] private sealed class ConstructionSave
    {
        public float elapsed;
        public bool isBuilding;
        public bool isComplete;
    }

    [Header("Construction")]
    [SerializeField, Min(0.1f)] private float constructionDuration = 8f;
    [SerializeField] private bool beginOnStart = true;
    [SerializeField] private string saveId;

    [Header("Visual state")]
    [SerializeField] private GameObject[] completedOnlyObjects;
    [SerializeField] private GameObject[] siteOnlyObjects;

    public string SaveId => saveId;
    public float Progress01 { get; private set; }
    public bool IsBuilding { get; private set; }
    public bool IsComplete { get; private set; }
    public event Action<float> ProgressChanged;
    public event Action ConstructionCompleted;
    private float elapsed;
    private bool restoredFromSave;

    private void Start()
    {
        ApplyVisualState(IsComplete);
        if (!restoredFromSave && beginOnStart) BeginConstruction();
    }

    private void Update()
    {
        if (!IsBuilding || IsComplete) return;
        elapsed = Mathf.Min(constructionDuration, elapsed + Time.deltaTime);
        Progress01 = Mathf.Clamp01(elapsed / constructionDuration);
        ProgressChanged?.Invoke(Progress01);
        if (elapsed >= constructionDuration) CompleteConstruction();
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

    public string CaptureSaveState()
    {
        return JsonUtility.ToJson(new ConstructionSave
        {
            elapsed = elapsed,
            isBuilding = IsBuilding,
            isComplete = IsComplete
        });
    }

    public void RestoreSaveState(string state)
    {
        ConstructionSave data = JsonUtility.FromJson<ConstructionSave>(state);
        if (data == null) return;
        elapsed = Mathf.Clamp(data.elapsed, 0f, constructionDuration);
        IsComplete = data.isComplete;
        IsBuilding = data.isBuilding && !IsComplete;
        Progress01 = IsComplete ? 1f : Mathf.Clamp01(elapsed / constructionDuration);
        restoredFromSave = true;
        ApplyVisualState(IsComplete);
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
            if (objects[i] != null) objects[i].SetActive(active);
    }
}