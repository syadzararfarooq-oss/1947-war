using System;
using System.Collections.Generic;
using UnityEngine;

namespace War1947.Skirmish
{
    public enum SkirmishPlayMode { SoloVsAI, LocalTeams }
    public enum SkirmishDifficulty { Easy, Normal, Hard, Expert }
    public enum SkirmishStartingResources { Low, Standard, High }
    public enum SkirmishFogMode { Off, Standard, Advanced }
    public enum SkirmishWeather { Clear, Rain, Fog, Night, Sandstorm }
    public enum SkirmishVictoryRule { MainCommandCentre, ObjectiveScore, HoldPoints }

    [Serializable]
    public sealed class SkirmishPlayerSlot
    {
        [Min(0)] public int slotIndex;
        public string countryId = "pakistan";
        [Min(0)] public int teamIndex;
        public bool isHuman;
        public SkirmishDifficulty difficulty = SkirmishDifficulty.Normal;
        public string displayName = "Player";
    }

    [CreateAssetMenu(menuName = "1947 WAR/Skirmish Match Settings", fileName = "SkirmishMatchSettings")]
    public sealed class SkirmishMatchSettings : ScriptableObject
    {
        public SkirmishPlayMode playMode = SkirmishPlayMode.SoloVsAI;
        [Min(2)] public int playerSlots = 2;
        [Min(1)] public int maxUnitsPerTeam = 40;
        public string mapId = "training_valley";
        public SkirmishStartingResources startingResources = SkirmishStartingResources.Standard;
        public SkirmishFogMode fogOfWar = SkirmishFogMode.Standard;
        public SkirmishWeather weather = SkirmishWeather.Clear;
        public SkirmishVictoryRule victoryRule = SkirmishVictoryRule.MainCommandCentre;
        [Min(0)] public int timeLimitMinutes;
        public bool neutralStructures;
        public bool sharedVision;
        public bool resourceSharing;
        public bool allowAllianceChanges;
        public bool allowBetrayal;
        public List<SkirmishPlayerSlot> slots = new List<SkirmishPlayerSlot>();

        public bool TryValidate(out string error)
        {
            if (playerSlots < 2 || playerSlots > 8) { error = "Player slots must be between 2 and 8."; return false; }
            if (slots == null || slots.Count != playerSlots) { error = "Create one slot entry for every player/AI slot."; return false; }
            if (maxUnitsPerTeam < 5 || maxUnitsPerTeam > 120) { error = "Unit cap must be between 5 and 120."; return false; }
            var seen = new HashSet<int>();
            var teams = new HashSet<int>();
            int humans = 0;
            foreach (var slot in slots)
            {
                if (slot == null || slot.slotIndex < 0 || slot.slotIndex >= playerSlots || !seen.Add(slot.slotIndex))
                { error = "Every slot needs a unique valid index."; return false; }
                if (string.IsNullOrWhiteSpace(slot.countryId)) { error = "Every slot must select a faction."; return false; }
                teams.Add(slot.teamIndex);
                if (slot.isHuman) humans++;
            }
            if (teams.Count < 2) { error = "At least two opposing teams are required."; return false; }
            if (playMode == SkirmishPlayMode.SoloVsAI && humans != 1) { error = "Solo vs AI requires exactly one human slot."; return false; }
            if (playMode == SkirmishPlayMode.LocalTeams && humans < 1) { error = "At least one human slot is required."; return false; }
            if (allowBetrayal && !allowAllianceChanges) { error = "Betrayal requires alliance changes."; return false; }
            error = null;
            return true;
        }
    }
}