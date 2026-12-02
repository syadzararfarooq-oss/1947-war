using UnityEngine;
using UnityEngine.UI;
using War1947.SaveSystem;

/// <summary>
/// Optional uGUI bridge for three save slots. Assign buttons and labels in the Inspector.
/// This script does not create the menu layout; it wires an existing Canvas menu.
/// </summary>
[DisallowMultipleComponent]
public sealed class SaveSlotMenuUI : MonoBehaviour
{
    [SerializeField] private Button[] saveButtons = new Button[SaveGameManager.SlotCount];
    [SerializeField] private Button[] loadButtons = new Button[SaveGameManager.SlotCount];
    [SerializeField] private Button[] deleteButtons = new Button[SaveGameManager.SlotCount];
    [SerializeField] private Text[] slotLabels = new Text[SaveGameManager.SlotCount];

    private void OnEnable()
    {
        WireButtons();
        Refresh();
    }

    private void WireButtons()
    {
        for (int i = 0; i < SaveGameManager.SlotCount; i++)
        {
            int slot = i + 1;
            if (saveButtons != null && i < saveButtons.Length && saveButtons[i] != null)
            {
                saveButtons[i].onClick.RemoveAllListeners();
                saveButtons[i].onClick.AddListener(() => Save(slot));
            }
            if (loadButtons != null && i < loadButtons.Length && loadButtons[i] != null)
            {
                loadButtons[i].onClick.RemoveAllListeners();
                loadButtons[i].onClick.AddListener(() => Load(slot));
            }
            if (deleteButtons != null && i < deleteButtons.Length && deleteButtons[i] != null)
            {
                deleteButtons[i].onClick.RemoveAllListeners();
                deleteButtons[i].onClick.AddListener(() => Delete(slot));
            }
        }
    }

    public void Save(int slot)
    {
        SaveGameManager manager = SaveGameManager.Instance;
        if (manager != null && manager.SaveSlot(slot)) Refresh();
        else Debug.LogWarning("Save failed. Check SaveGameManager and unique SaveIds.");
    }

    public void Load(int slot)
    {
        SaveGameManager manager = SaveGameManager.Instance;
        if (manager == null || !manager.LoadSlot(slot))
            Debug.LogWarning("No valid save found in slot " + slot + ".");
    }

    public void Delete(int slot)
    {
        SaveGameManager manager = SaveGameManager.Instance;
        if (manager != null && manager.DeleteSave(slot)) Refresh();
    }

    public void Refresh()
    {
        SaveGameManager manager = SaveGameManager.Instance;
        for (int i = 0; i < SaveGameManager.SlotCount; i++)
        {
            int slot = i + 1;
            bool occupied = manager != null && manager.HasSave(slot);
            if (loadButtons != null && i < loadButtons.Length && loadButtons[i] != null)
                loadButtons[i].interactable = occupied;
            if (deleteButtons != null && i < deleteButtons.Length && deleteButtons[i] != null)
                deleteButtons[i].interactable = occupied;
            if (slotLabels != null && i < slotLabels.Length && slotLabels[i] != null)
                slotLabels[i].text = occupied ? "Slot " + slot + " — Saved game" : "Slot " + slot + " — Empty";
        }
    }
}
