using System;
using System.Collections.Generic;

namespace War1947.Skirmish
{
    [Serializable]
    public sealed class SkirmishCountryEntry
    {
        public string id;
        public string displayName;
        public string region;
        public string rosterTier;
        public bool isInitiallyPlayable;
    }

    public static class SkirmishCountryCatalog
    {
        private static readonly List<SkirmishCountryEntry> Entries = new List<SkirmishCountryEntry>
        {
            new SkirmishCountryEntry { id = "pakistan", displayName = "Pakistan", region = "South Asia", rosterTier = "Initial playable faction", isInitiallyPlayable = true },
            new SkirmishCountryEntry { id = "india", displayName = "India", region = "South Asia", rosterTier = "Initial playable faction", isInitiallyPlayable = true },
            new SkirmishCountryEntry { id = "united_states", displayName = "United States", region = "North America", rosterTier = "Directory placeholder", isInitiallyPlayable = false },
            new SkirmishCountryEntry { id = "united_kingdom", displayName = "United Kingdom", region = "Europe", rosterTier = "Directory placeholder", isInitiallyPlayable = false },
            new SkirmishCountryEntry { id = "china", displayName = "China", region = "East Asia", rosterTier = "Directory placeholder", isInitiallyPlayable = false },
            new SkirmishCountryEntry { id = "russia", displayName = "Russia", region = "Europe/Asia", rosterTier = "Directory placeholder", isInitiallyPlayable = false }
        };
        public static IReadOnlyList<SkirmishCountryEntry> All => Entries;
        public static bool TryGet(string id, out SkirmishCountryEntry entry)
        {
            entry = Entries.Find(x => string.Equals(x.id, id, StringComparison.OrdinalIgnoreCase));
            return entry != null;
        }
    }
}