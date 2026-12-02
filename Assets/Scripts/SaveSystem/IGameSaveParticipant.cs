namespace War1947.SaveSystem
{
    /// <summary>
    /// Implement this interface on scene objects whose runtime state must survive a save/load.
    /// SaveId must be stable and unique within a scene.
    /// </summary>
    public interface IGameSaveParticipant
    {
        string SaveId { get; }
        string CaptureSaveState();
        void RestoreSaveState(string state);
    }
}
