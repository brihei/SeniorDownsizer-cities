// <copyright file="SeniorDownsizer.cs" company="Brian P. Heick ">
// Copyright (c) Brian p. Heick (brihei). All rights reserved.
// Licensed under the MIT license. See LICENSE.txt file in the project root for full license information.
// </copyright>

using System;
using ICities;
using ColossalFramework;
using System.Reflection;

namespace SeniorDownsizer
{
    /// <summary>
    /// Summary of function: Centralizes persistent mod settings backed by ColossalFramework's GameSettings (.cgs) serializer.
    /// Remarks, usage and other pertinent details: Automatically initializes default values when SeniorDownsizer.cgs has no saved entry,
    /// and loads existing values on subsequent runs.
    /// </summary>
    public static class ModSettings
    {
        public const string SettingsFileName = "SeniorDownsizer";

        public const bool DefaultEnabled = true; // Is it on?
        public const bool DefaultFallbackToHighDensity = true; // If there is no space in the tagged district or not setup, fail over moving seniors to higher density areas
        public const bool DefaultEvictNonSeniorsInTaggedDistrict = true; // Evicts and cims that are not considered seniors within the district
        public const bool DefaultLockEmptyTaggedUnits = true; // Locks the unit from other cims moving in
        public const bool DefaultRequireUnemployed = false; // Require that seniors be unemployed before moving them
        public const bool DefaultAggregateSeniorsInUnits = true; // Aggregate the seniors into a single unit until it is filled. Prevents single occupancy!
        public const int DefaultScanIntervalSeconds = 3; // 3s base step (+6 frames / ~100ms offset applied in thread)
        public const int DefaultBuildingsPerTick = 256; // Scan this many buildings per simulation tick
        public const int DefaultMaxUnitsPerBuilding = 64; // The max units in the vanilla building
        public const int DefaultSeniorAgeThreshold = 180; // Vanilla Citizen.AGE_LIMIT_ADULT (Senior transition)
        public const int DefaultMinSeniorCount = 1; // Mimimum number
        public const int DefaultMaxSeniorCount = 5; // Vanilla unit maximum head count
        public const string DefaultDistrictTag = "[Senior]"; // The default tag for a senior only district

        public static readonly SavedBool Enabled = new SavedBool("enabled", SettingsFileName, DefaultEnabled, true);
        public static readonly SavedBool FallbackToHighDensity = new SavedBool("fallbackHighDensity", SettingsFileName, DefaultFallbackToHighDensity, true);
        public static readonly SavedBool EvictNonSeniorsInTaggedDistrict = new SavedBool("evictNonSeniorsInTaggedDistrict", SettingsFileName, DefaultEvictNonSeniorsInTaggedDistrict, true);
        public static readonly SavedBool LockEmptyTaggedUnits = new SavedBool("lockEmptyTaggedUnits", SettingsFileName, DefaultLockEmptyTaggedUnits, true);
        public static readonly SavedBool RequireUnemployed = new SavedBool("requireUnemployed", SettingsFileName, DefaultRequireUnemployed, true);
        public static readonly SavedBool AggregateSeniorsInUnits = new SavedBool("aggregateSeniorsInUnits", SettingsFileName, DefaultAggregateSeniorsInUnits, true);
        public static readonly SavedInt ScanIntervalSeconds = new SavedInt("scanIntervalSeconds", SettingsFileName, DefaultScanIntervalSeconds, true);
        public static readonly SavedInt BuildingsPerTick = new SavedInt("buildingsPerTick", SettingsFileName, DefaultBuildingsPerTick, true);
        public static readonly SavedInt MaxUnitsPerBuilding = new SavedInt("maxUnitsPerBuilding", SettingsFileName, DefaultMaxUnitsPerBuilding, true);
        public static readonly SavedInt SeniorAgeThreshold = new SavedInt("seniorAgeThreshold", SettingsFileName, DefaultSeniorAgeThreshold, true);
        public static readonly SavedInt MinSeniorCount = new SavedInt("minSeniorCount", SettingsFileName, DefaultMinSeniorCount, true);
        public static readonly SavedInt MaxSeniorCount = new SavedInt("maxSeniorCount", SettingsFileName, DefaultMaxSeniorCount, true);
        public static readonly SavedString DistrictTag = new SavedString("districtTag", SettingsFileName, DefaultDistrictTag, true);

        static ModSettings()
        {
            if (GameSettings.FindSettingsFileByName(SettingsFileName) == null)
            {
                GameSettings.AddSettingsFile(new SettingsFile[] { new SettingsFile { fileName = SettingsFileName } });
            }
        }
    }

    /// <summary>
    /// Summary of function: Registers the Senior Downsizer mod in Content Manager and builds its Options -> Mod Settings UI.
    /// Remarks, usage and other pertinent details: Organizes settings into General, Demographic & Simulation Tuning, and Advanced Settings groups,
    /// exposing dropdowns for count bounds and age thresholds alongside numeric textboxes for pass limits and per-building unit caps.
    /// </summary>
    public class ModInfo : IUserMod
    {
        private static readonly string[] CountOptions = new string[]
        {
            "1", "2", "3", "4", "5", "6", "7", "8", "9", "10"
        };

        private static readonly int[] AgeValues = new int[]
        {
            150, 165, 180, 195, 210, 225, 240
        };

        private static readonly string[] AgeLabels = new string[]
        {
            "At least 150 (~50 in-game yrs)",
            "At least 165 (~55 in-game yrs)",
            "At least 180 (~60 in-game yrs - Vanilla Senior)",
            "At least 195 (~65 in-game yrs)",
            "At least 210 (~70 in-game yrs)",
            "At least 225 (~75 in-game yrs)",
            "At least 240 (~80 in-game yrs)"
        };

        public string Name
        {
            get { return "Senior Downsizer " + Assembly.GetExecutingAssembly().GetName().Version; }
        }

        public string Description
        {
            get { return "Moves senior citizens into tagged senior districts from all residential zones or from low-density homes into open high-density apartments. May cause large population shifts!"; }
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            UIHelperBase generalGroup = helper.AddGroup("General");

            generalGroup.AddCheckbox(
                "Enable Household Relocation",
                ModSettings.Enabled.value,
                delegate (bool isChecked) { ModSettings.Enabled.value = isChecked; }
            );

            generalGroup.AddCheckbox(
                "Fail Over to High-Density Residential When Tagged Districts Are Full",
                ModSettings.FallbackToHighDensity.value,
                delegate (bool isChecked) { ModSettings.FallbackToHighDensity.value = isChecked; }
            );

            generalGroup.AddCheckbox(
                "Relocate or Evict Non-Senior Households From Tagged Districts",
                ModSettings.EvictNonSeniorsInTaggedDistrict.value,
                delegate (bool isChecked) { ModSettings.EvictNonSeniorsInTaggedDistrict.value = isChecked; }
            );

            generalGroup.AddCheckbox(
                "Lock Empty Units in Tagged Districts Against Vanilla Immigration",
                ModSettings.LockEmptyTaggedUnits.value,
                delegate (bool isChecked) { ModSettings.LockEmptyTaggedUnits.value = isChecked; }
            );

            generalGroup.AddCheckbox(
                "Aggregate Single Seniors Into Shared Units (Up to 5 Per Unit)",
                ModSettings.AggregateSeniorsInUnits.value,
                delegate (bool isChecked) { ModSettings.AggregateSeniorsInUnits.value = isChecked; }
            );

            generalGroup.AddCheckbox(
                "Require Seniors to Have No Active Workplace Before Moving",
                ModSettings.RequireUnemployed.value,
                delegate (bool isChecked) { ModSettings.RequireUnemployed.value = isChecked; }
            );

            generalGroup.AddTextfield(
                "Target District Name Tag",
                ModSettings.DistrictTag.value,
                delegate (string text)
                {
                    ModSettings.DistrictTag.value = string.IsNullOrEmpty(text) ? ModSettings.DefaultDistrictTag : text;
                }
            );

            UIHelperBase tuningGroup = helper.AddGroup("Demographic & Simulation Tuning");

            int ageDefaultIndex = GetAgeOptionIndex(ModSettings.SeniorAgeThreshold.value);
            tuningGroup.AddDropdown(
                "Senior Age Threshold",
                AgeLabels,
                ageDefaultIndex,
                delegate (int index)
                {
                    if (index >= 0 && index < AgeValues.Length)
                    {
                        ModSettings.SeniorAgeThreshold.value = AgeValues[index];
                    }
                }
            );

            int minDefaultIndex = ClampIndex(ModSettings.MinSeniorCount.value - 1, 0, CountOptions.Length - 1);
            tuningGroup.AddDropdown(
                "Minimum Qualifying Seniors in Unit",
                CountOptions,
                minDefaultIndex,
                delegate (int index)
                {
                    if (index >= 0 && index < CountOptions.Length)
                    {
                        ModSettings.MinSeniorCount.value = index + 1;
                    }
                }
            );

            int maxDefaultIndex = ClampIndex(ModSettings.MaxSeniorCount.value - 1, 0, CountOptions.Length - 1);
            tuningGroup.AddDropdown(
                "Maximum Qualifying Seniors in Unit",
                CountOptions,
                maxDefaultIndex,
                delegate (int index)
                {
                    if (index >= 0 && index < CountOptions.Length)
                    {
                        ModSettings.MaxSeniorCount.value = index + 1;
                    }
                }
            );

            tuningGroup.AddTextfield(
                "Scan Interval in Seconds (0 = Every Frame, 3s Steps + ~100ms Offset)",
                ModSettings.ScanIntervalSeconds.value.ToString(),
                delegate (string text)
                {
                    int parsed;
                    if (int.TryParse(text, out parsed))
                    {
                        if (parsed < 0) parsed = 0;
                        if (parsed > 3600) parsed = 3600;
                        ModSettings.ScanIntervalSeconds.value = parsed;
                    }
                }
            );

            tuningGroup.AddTextfield(
                "Buildings Scanned Per Active Pass",
                ModSettings.BuildingsPerTick.value.ToString(),
                delegate (string text)
                {
                    int parsed;
                    if (int.TryParse(text, out parsed))
                    {
                        if (parsed < 1) parsed = 1;
                        if (parsed > 65535) parsed = 65535;
                        ModSettings.BuildingsPerTick.value = parsed;
                    }
                }
            );

            UIHelperBase advancedGroup = helper.AddGroup("Advanced Settings");

            advancedGroup.AddTextfield(
                "Max Units Scanned Per Building (Default: 64, Range: 1-4096)",
                ModSettings.MaxUnitsPerBuilding.value.ToString(),
                delegate (string text)
                {
                    int parsed;
                    if (int.TryParse(text, out parsed))
                    {
                        if (parsed < 1) parsed = 1;
                        if (parsed > 4096) parsed = 4096;
                        ModSettings.MaxUnitsPerBuilding.value = parsed;
                    }
                }
            );
        }

        private static int GetAgeOptionIndex(int savedAge)
        {
            int closestIndex = 2; // Default to 180
            int smallestDiff = int.MaxValue;

            for (int i = 0; i < AgeValues.Length; i++)
            {
                int diff = Math.Abs(AgeValues[i] - savedAge);
                if (diff < smallestDiff)
                {
                    smallestDiff = diff;
                    closestIndex = i;
                }
            }

            return closestIndex;
        }

        private static int ClampIndex(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }

    /// <summary>
    /// Summary of function: Periodically scans residential buildings on the simulation thread to relocate qualifying seniors
    /// into tagged districts (strictly prioritized over high-density failover), backfills tagged districts, and locks empty tagged units.
    /// Remarks, usage and other pertinent details: Clears CitizenUnit.Flags.Home on unoccupied units in tagged districts so vanilla
    /// residential immigration cannot claim open slots between senior arrivals or after cim deaths, restoring Flags.Home on placement or release.
    /// </summary>
    public class DownsizerThread : ThreadingExtensionBase
    {
        private const int FramesPerSecond = 60;
        private const int OffsetFrames = 6; // ~100ms outward offset at 60 sim frames/sec (16.67ms/frame)

        private int _frameCounter = 0;
        private ushort _scanCursor = 1;
        private ushort _highDensityCursor = 1;
        private ushort _evictTargetCursor = 1;
        private ushort _pullCursor = 1;
        private int _taggedTargetIndex = 0;

        private bool[] _seniorDistrictCache;
        private ushort[] _taggedBuildingIds = new ushort[256];
        private int _taggedBuildingCount = 0;

        public override void OnReleased()
        {
            RestoreAllLockedUnits();
            base.OnReleased();
        }

        public override void OnAfterSimulationFrame()
        {
            BuildingManager bm = Singleton<BuildingManager>.instance;
            CitizenManager cm = Singleton<CitizenManager>.instance;
            DistrictManager dm = Singleton<DistrictManager>.instance;

            if (bm == null || bm.m_buildings == null || bm.m_buildings.m_buffer == null) return;
            if (cm == null || cm.m_units == null || cm.m_units.m_buffer == null) return;
            if (cm.m_citizens == null || cm.m_citizens.m_buffer == null) return;
            if (dm == null || dm.m_districts == null || dm.m_districts.m_buffer == null) return;

            if (!ModSettings.Enabled.value)
            {
                if (_taggedBuildingCount > 0)
                {
                    RestoreAllLockedUnits();
                    _taggedBuildingCount = 0;
                }
                return;
            }

            SimulationManager sim = Singleton<SimulationManager>.instance;
            if (sim == null || sim.SimulationPaused) return;

            int intervalSeconds = ModSettings.ScanIntervalSeconds.value;
            if (intervalSeconds < 0) intervalSeconds = ModSettings.DefaultScanIntervalSeconds;

            if (intervalSeconds > 0)
            {
                int frameInterval = (intervalSeconds * FramesPerSecond) + OffsetFrames;
                _frameCounter++;
                if (_frameCounter < frameInterval) return;
                _frameCounter = 0;
            }

            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            int maxBuildings = buildingBuffer.Length;
            if (maxBuildings <= 1) return;

            int buildingsPerTick = ModSettings.BuildingsPerTick.value;
            if (buildingsPerTick < 1) buildingsPerTick = ModSettings.DefaultBuildingsPerTick;
            if (buildingsPerTick >= maxBuildings) buildingsPerTick = maxBuildings - 1;

            int maxUnitsPerBuilding = ModSettings.MaxUnitsPerBuilding.value;
            if (maxUnitsPerBuilding < 1) maxUnitsPerBuilding = ModSettings.DefaultMaxUnitsPerBuilding;
            if (maxUnitsPerBuilding > 4096) maxUnitsPerBuilding = 4096;

            int seniorAgeThreshold = ModSettings.SeniorAgeThreshold.value;
            if (seniorAgeThreshold < 1) seniorAgeThreshold = ModSettings.DefaultSeniorAgeThreshold;

            int minSeniors = ModSettings.MinSeniorCount.value;
            int maxSeniors = ModSettings.MaxSeniorCount.value;
            if (minSeniors < 1) minSeniors = 1;
            if (maxSeniors > 10) maxSeniors = 10;
            if (minSeniors > maxSeniors) minSeniors = maxSeniors;

            bool fallbackHighDensity = ModSettings.FallbackToHighDensity.value;
            bool evictNonSeniors = ModSettings.EvictNonSeniorsInTaggedDistrict.value;
            bool lockEmptyUnits = ModSettings.LockEmptyTaggedUnits.value;
            bool requireUnemployed = ModSettings.RequireUnemployed.value;
            bool aggregateUnits = ModSettings.AggregateSeniorsInUnits.value;
            string districtTag = ModSettings.DistrictTag.value;
            if (string.IsNullOrEmpty(districtTag)) districtTag = ModSettings.DefaultDistrictTag;

            bool hasTaggedDistricts = RefreshDistrictAndBuildingCache(bm, cm, dm, districtTag, lockEmptyUnits, maxUnitsPerBuilding);
            bool seniorPoolEmptyThisPass = false;

            // Step 1: Maintain all cached tagged district buildings directly each pass (evict non-seniors, backfill seniors, and lock remaining empty units)
            if (hasTaggedDistricts && _taggedBuildingCount > 0)
            {
                for (int t = 0; t < _taggedBuildingCount; t++)
                {
                    ushort taggedId = _taggedBuildingIds[t];
                    if (taggedId == 0 || taggedId >= maxBuildings) continue;

                    Building tb = buildingBuffer[taggedId];
                    if ((tb.m_flags & Building.Flags.Created) == 0) continue;
                    if ((tb.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                    MaintainTaggedBuilding(
                        taggedId,
                        tb.m_citizenUnits,
                        bm,
                        cm,
                        dm,
                        seniorAgeThreshold,
                        requireUnemployed,
                        aggregateUnits,
                        evictNonSeniors,
                        lockEmptyUnits,
                        minSeniors,
                        maxSeniors,
                        maxUnitsPerBuilding,
                        ref seniorPoolEmptyThisPass
                    );
                }
            }

            // Step 2: Roll through non-tagged residential buildings to push qualifying seniors into tagged districts or high-density failover
            if (_scanCursor < 1 || _scanCursor >= maxBuildings) _scanCursor = 1;

            for (int i = 0; i < buildingsPerTick; i++)
            {
                ushort buildingId = _scanCursor++;
                if (_scanCursor >= maxBuildings) _scanCursor = 1;

                Building b = buildingBuffer[buildingId];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                BuildingInfo info = b.Info;
                if (info == null || info.m_class == null) continue;
                if (info.m_class.m_service != ItemClass.Service.Residential) continue;

                byte districtId = dm.GetDistrict(b.m_position);
                if (IsTaggedDistrict(districtId)) continue;

                bool isLowDensity = IsLowDensityResidential(info.m_class.m_subService);
                if ((!hasTaggedDistricts || _taggedBuildingCount == 0) && !isLowDensity) continue;

                ProcessBuildingUnits(
                    buildingId,
                    b.m_citizenUnits,
                    isLowDensity,
                    bm,
                    cm,
                    seniorAgeThreshold,
                    requireUnemployed,
                    aggregateUnits,
                    minSeniors,
                    maxSeniors,
                    maxUnitsPerBuilding,
                    hasTaggedDistricts,
                    fallbackHighDensity
                );
            }

            //DebugOutputPanel.AddMessage(PluginManager.MessageType.Message, "TickTok");

        }

        /// <summary>
        /// Summary of function: Restores CitizenUnit.Flags.Home on any unoccupied units across cached tagged buildings.
        /// Remarks, usage and other pertinent details: Called when the mod is released, disabled, or when unit locking is toggled off
        /// so buildings return cleanly to standard vanilla immigration behavior.
        /// </summary>
        private void RestoreAllLockedUnits()
        {
            BuildingManager bm = Singleton<BuildingManager>.instance;
            CitizenManager cm = Singleton<CitizenManager>.instance;
            if (bm == null || bm.m_buildings == null || bm.m_buildings.m_buffer == null) return;
            if (cm == null || cm.m_units == null || cm.m_units.m_buffer == null) return;

            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            int maxBuildings = buildingBuffer.Length;
            int maxUnits = unitBuffer.Length;
            int maxUnitsPerBuilding = ModSettings.MaxUnitsPerBuilding.value;
            if (maxUnitsPerBuilding < 1) maxUnitsPerBuilding = ModSettings.DefaultMaxUnitsPerBuilding;
            if (maxUnitsPerBuilding > 4096) maxUnitsPerBuilding = 4096;

            for (int i = 0; i < _taggedBuildingCount; i++)
            {
                ushort id = _taggedBuildingIds[i];
                if (id == 0 || id >= maxBuildings) continue;

                Building b = buildingBuffer[id];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;

                UnlockBuildingUnits(b.m_citizenUnits, unitBuffer, maxUnits, maxUnitsPerBuilding);
            }
        }

        /// <summary>
        /// Summary of function: Ensures every linked unit in a residential building has CitizenUnit.Flags.Home restored.
        /// Remarks, usage and other pertinent details: Prevents locked units from remaining hidden if a district is untagged or locking is disabled.
        /// </summary>
        private void UnlockBuildingUnits(uint firstUnitId, CitizenUnit[] unitBuffer, int maxUnits, int maxUnitsPerBuilding)
        {
            uint unitId = firstUnitId;
            int guard = 0;

            while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
            {
                CitizenUnit unit = unitBuffer[unitId];
                uint nextUnit = unit.m_nextUnit;

                if ((unit.m_flags & CitizenUnit.Flags.Created) != 0 && (unit.m_flags & CitizenUnit.Flags.Home) == 0)
                {
                    unitBuffer[unitId].m_flags |= CitizenUnit.Flags.Home;
                }

                unitId = nextUnit;
            }
        }

        /// <summary>
        /// Summary of function: Evaluates whether a citizen meets the configured senior age and optional unemployment criteria.
        /// Remarks, usage and other pertinent details: Avoids blocking newly transitioned seniors whose m_workBuilding reference has not yet cleared
        /// unless RequireUnemployed is explicitly enabled.
        /// </summary>
        private bool IsQualifyingSenior(Citizen c, int seniorAgeThreshold, bool requireUnemployed)
        {
            if (c.Age < seniorAgeThreshold) return false;
            if (requireUnemployed && c.m_workBuilding != 0) return false;
            return true;
        }

        /// <summary>
        /// Summary of function: Identifies whether a residential sub-service is low-density (standard or eco).
        /// Remarks, usage and other pertinent details: Supports both base ResidentialLow and Green Cities ResidentialLowEco.
        /// </summary>
        private bool IsLowDensityResidential(ItemClass.SubService subService)
        {
            return subService == ItemClass.SubService.ResidentialLow ||
                   subService == ItemClass.SubService.ResidentialLowEco;
        }

        /// <summary>
        /// Summary of function: Identifies whether a residential sub-service is high-density (standard or eco).
        /// Remarks, usage and other pertinent details: Supports both base ResidentialHigh and Green Cities ResidentialHighEco.
        /// </summary>
        private bool IsHighDensityResidential(ItemClass.SubService subService)
        {
            return subService == ItemClass.SubService.ResidentialHigh ||
                   subService == ItemClass.SubService.ResidentialHighEco;
        }

        /// <summary>
        /// Summary of function: Bounds-checked helper determining whether a district ID is marked as a tagged senior district.
        /// Remarks, usage and other pertinent details: Validates the district ID against the live _seniorDistrictCache length before indexing.
        /// </summary>
        private bool IsTaggedDistrict(byte districtId)
        {
            if (districtId == 0 || _seniorDistrictCache == null || districtId >= _seniorDistrictCache.Length)
            {
                return false;
            }
            return _seniorDistrictCache[districtId];
        }

        /// <summary>
        /// Summary of function: Rebuilds both the district tag lookup table and the compact list of residential building IDs inside tagged districts.
        /// Remarks, usage and other pertinent details: Also unlocks any previously cached buildings that are no longer in a tagged district
        /// or when lockEmptyUnits is turned off.
        /// </summary>
        private bool RefreshDistrictAndBuildingCache(
            BuildingManager bm,
            CitizenManager cm,
            DistrictManager dm,
            string tag,
            bool lockEmptyUnits,
            int maxUnitsPerBuilding)
        {
            District[] districtBuffer = dm.m_districts.m_buffer;
            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;

            int districtUpperBound = districtBuffer.Length;
            int maxBuildings = buildingBuffer.Length;
            int maxUnits = unitBuffer.Length;

            if (districtUpperBound <= 1)
            {
                if (_taggedBuildingCount > 0)
                {
                    RestoreAllLockedUnits();
                    _taggedBuildingCount = 0;
                }
                return false;
            }

            if (_seniorDistrictCache == null || _seniorDistrictCache.Length != districtUpperBound)
            {
                _seniorDistrictCache = new bool[districtUpperBound];
            }

            bool anyFound = false;
            _seniorDistrictCache[0] = false;

            for (int d = 1; d < districtUpperBound; d++)
            {
                if ((districtBuffer[d].m_flags & District.Flags.Created) != 0)
                {
                    string name = dm.GetDistrictName(d);
                    bool match = !string.IsNullOrEmpty(name) && name.Contains(tag);
                    _seniorDistrictCache[d] = match;
                    if (match) anyFound = true;
                }
                else
                {
                    _seniorDistrictCache[d] = false;
                }
            }

            // Unlock any previously tagged buildings that are no longer tagged (e.g., player renamed or erased the district)
            for (int prev = 0; prev < _taggedBuildingCount; prev++)
            {
                ushort prevId = _taggedBuildingIds[prev];
                if (prevId == 0 || prevId >= maxBuildings) continue;

                Building pb = buildingBuffer[prevId];
                if ((pb.m_flags & Building.Flags.Created) == 0) continue;

                byte prevDistrict = dm.GetDistrict(pb.m_position);
                if (!lockEmptyUnits || !IsTaggedDistrict(prevDistrict))
                {
                    UnlockBuildingUnits(pb.m_citizenUnits, unitBuffer, maxUnits, maxUnitsPerBuilding);
                }
            }

            _taggedBuildingCount = 0;
            if (!anyFound) return false;

            for (int id = 1; id < maxBuildings; id++)
            {
                Building b = buildingBuffer[id];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                BuildingInfo info = b.Info;
                if (info == null || info.m_class == null || info.m_class.m_service != ItemClass.Service.Residential) continue;

                byte districtId = dm.GetDistrict(b.m_position);
                if (!IsTaggedDistrict(districtId)) continue;

                if (_taggedBuildingCount >= _taggedBuildingIds.Length)
                {
                    ushort[] expanded = new ushort[_taggedBuildingIds.Length * 2];
                    Array.Copy(_taggedBuildingIds, expanded, _taggedBuildingIds.Length);
                    _taggedBuildingIds = expanded;
                }

                _taggedBuildingIds[_taggedBuildingCount++] = (ushort)id;
            }

            return true;
        }

        /// <summary>
        /// Summary of function: Checks whether a building has available senior capacity, recognizing both unlocked and mod-locked empty units.
        /// Remarks, usage and other pertinent details: Counts any created unit in the building's chain (up to maxUnitsPerBuilding) with 0 occupants
        /// as available senior space, plus partially occupied senior units (1..4 occupants) when aggregation is enabled.
        /// </summary>
        private bool HasSeniorCapacityInBuilding(
            Building b,
            CitizenManager cm,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int maxUnitsPerBuilding)
        {
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            Citizen[] citizenBuffer = cm.m_citizens.m_buffer;
            int maxUnits = unitBuffer.Length;
            int maxCitizens = citizenBuffer.Length;

            uint unitId = b.m_citizenUnits;
            int guard = 0;

            while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
            {
                CitizenUnit unit = unitBuffer[unitId];
                uint nextUnit = unit.m_nextUnit;

                if ((unit.m_flags & CitizenUnit.Flags.Created) != 0)
                {
                    int occupied = 0;
                    bool hasNonSenior = false;

                    for (int slot = 0; slot < 5; slot++)
                    {
                        uint cid = unit.GetCitizen(slot);
                        if (cid == 0 || cid >= (uint)maxCitizens) continue;

                        Citizen c = citizenBuffer[cid];
                        if ((c.m_flags & Citizen.Flags.Created) == 0) continue;

                        occupied++;
                        if (!IsQualifyingSenior(c, seniorAgeThreshold, requireUnemployed))
                        {
                            hasNonSenior = true;
                        }
                    }

                    if (occupied == 0) return true;
                    if (aggregateUnits && (unit.m_flags & CitizenUnit.Flags.Home) != 0 && !hasNonSenior && occupied < 5)
                    {
                        return true;
                    }
                }

                unitId = nextUnit;
            }

            return false;
        }

        /// <summary>
        /// Summary of function: Places qualifying seniors into targetBuildingId, automatically unlocking CitizenUnit.Flags.Home on target units
        /// before calling Citizen.SetHome.
        /// Remarks, usage and other pertinent details: Handles both shared 5-slot aggregation and separate household placement across locked or unlocked units.
        /// </summary>
        private int PlaceSeniorsInBuilding(
            uint[] seniorIds,
            int seniorCount,
            ushort targetBuildingId,
            BuildingManager bm,
            CitizenManager cm,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int maxUnitsPerBuilding)
        {
            if (seniorCount <= 0) return 0;

            if (aggregateUnits)
            {
                return AggregateSeniorsIntoBuilding(
                    seniorIds,
                    seniorCount,
                    targetBuildingId,
                    bm,
                    cm,
                    seniorAgeThreshold,
                    requireUnemployed,
                    maxUnitsPerBuilding
                );
            }

            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            Citizen[] citizenBuffer = cm.m_citizens.m_buffer;
            int maxUnits = unitBuffer.Length;
            int maxCitizens = citizenBuffer.Length;

            if (targetBuildingId == 0 || targetBuildingId >= buildingBuffer.Length) return 0;

            uint unitId = buildingBuffer[targetBuildingId].m_citizenUnits;
            int guard = 0;

            while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
            {
                CitizenUnit unit = unitBuffer[unitId];
                uint nextUnit = unit.m_nextUnit;

                if ((unit.m_flags & CitizenUnit.Flags.Created) != 0)
                {
                    int occupied = 0;
                    for (int slot = 0; slot < 5; slot++)
                    {
                        uint cid = unit.GetCitizen(slot);
                        if (cid != 0 && cid < (uint)maxCitizens && (citizenBuffer[cid].m_flags & Citizen.Flags.Created) != 0)
                        {
                            occupied++;
                        }
                    }

                    if (occupied == 0)
                    {
                        unitBuffer[unitId].m_flags |= CitizenUnit.Flags.Home;
                        int toPlace = seniorCount > 5 ? 5 : seniorCount;
                        for (int m = 0; m < toPlace; m++)
                        {
                            citizenBuffer[seniorIds[m]].SetHome(seniorIds[m], 0, unitId);
                        }
                        return toPlace;
                    }
                }

                unitId = nextUnit;
            }

            return 0;
        }

        /// <summary>
        /// Summary of function: Assigns qualifying seniors into targetBuildingId by filling partially occupied senior Home units first
        /// before unlocking and filling empty units.
        /// Remarks, usage and other pertinent details: Restores CitizenUnit.Flags.Home on empty locked units right before assigning seniors via
        /// Citizen.SetHome(cid, 0, unitId).
        /// </summary>
        private int AggregateSeniorsIntoBuilding(
            uint[] seniorIds,
            int seniorCount,
            ushort targetBuildingId,
            BuildingManager bm,
            CitizenManager cm,
            int seniorAgeThreshold,
            bool requireUnemployed,
            int maxUnitsPerBuilding)
        {
            if (seniorCount <= 0) return 0;

            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            Citizen[] citizenBuffer = cm.m_citizens.m_buffer;

            int maxBuildings = buildingBuffer.Length;
            int maxUnits = unitBuffer.Length;
            int maxCitizens = citizenBuffer.Length;

            if (targetBuildingId == 0 || targetBuildingId >= maxBuildings) return 0;

            Building b = buildingBuffer[targetBuildingId];
            int placed = 0;

            // Pass 1: Top off partially filled senior-only units (1..4 occupants) first
            uint unitId = b.m_citizenUnits;
            int guard = 0;

            while (placed < seniorCount && unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
            {
                CitizenUnit unit = unitBuffer[unitId];
                uint nextUnit = unit.m_nextUnit;

                if ((unit.m_flags & CitizenUnit.Flags.Home) != 0)
                {
                    int occupied = 0;
                    bool hasNonSenior = false;

                    for (int slot = 0; slot < 5; slot++)
                    {
                        uint cid = unit.GetCitizen(slot);
                        if (cid == 0 || cid >= (uint)maxCitizens) continue;

                        Citizen c = citizenBuffer[cid];
                        if ((c.m_flags & Citizen.Flags.Created) == 0) continue;

                        occupied++;
                        if (!IsQualifyingSenior(c, seniorAgeThreshold, requireUnemployed))
                        {
                            hasNonSenior = true;
                            break;
                        }
                    }

                    if (!hasNonSenior && occupied > 0 && occupied < 5)
                    {
                        int freeSlots = 5 - occupied;
                        while (placed < seniorCount && freeSlots > 0)
                        {
                            uint moveCid = seniorIds[placed++];
                            citizenBuffer[moveCid].SetHome(moveCid, 0, unitId);
                            freeSlots--;
                        }
                    }
                }

                unitId = nextUnit;
            }

            // Pass 2: Unlock and fill completely empty units (0 occupants, whether currently locked or unlocked)
            unitId = b.m_citizenUnits;
            guard = 0;

            while (placed < seniorCount && unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
            {
                CitizenUnit unit = unitBuffer[unitId];
                uint nextUnit = unit.m_nextUnit;

                if ((unit.m_flags & CitizenUnit.Flags.Created) != 0)
                {
                    int occupied = 0;
                    for (int slot = 0; slot < 5; slot++)
                    {
                        uint cid = unit.GetCitizen(slot);
                        if (cid == 0 || cid >= (uint)maxCitizens) continue;

                        Citizen c = citizenBuffer[cid];
                        if ((c.m_flags & Citizen.Flags.Created) == 0) continue;

                        occupied++;
                    }

                    if (occupied == 0)
                    {
                        unitBuffer[unitId].m_flags |= CitizenUnit.Flags.Home;
                        int freeSlots = 5;
                        while (placed < seniorCount && freeSlots > 0)
                        {
                            uint moveCid = seniorIds[placed++];
                            citizenBuffer[moveCid].SetHome(moveCid, 0, unitId);
                            freeSlots--;
                        }
                    }
                }

                unitId = nextUnit;
            }

            return placed;
        }

        /// <summary>
        /// Summary of function: Maintains a residential building inside a tagged senior district by evicting non-seniors, backfilling with
        /// qualifying seniors, and locking any remaining unoccupied units so vanilla immigration cannot claim them after cim deaths or vacancies.
        /// Remarks, usage and other pertinent details: Strips CitizenUnit.Flags.Home from empty units when lockEmptyUnits is true; units are
        /// automatically re-unlocked as soon as seniors are placed into them.
        /// </summary>
        private void MaintainTaggedBuilding(
            ushort sourceBuildingId,
            uint firstUnitId,
            BuildingManager bm,
            CitizenManager cm,
            DistrictManager dm,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            bool evictNonSeniors,
            bool lockEmptyUnits,
            int minSeniors,
            int maxSeniors,
            int maxUnitsPerBuilding,
            ref bool seniorPoolEmptyThisPass)
        {
            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            Citizen[] citizenBuffer = cm.m_citizens.m_buffer;
            int maxUnits = unitBuffer.Length;
            int maxCitizens = citizenBuffer.Length;

            if (evictNonSeniors)
            {
                uint unitId = firstUnitId;
                int guard = 0;

                while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
                {
                    CitizenUnit unit = unitBuffer[unitId];
                    uint nextUnit = unit.m_nextUnit;

                    if ((unit.m_flags & CitizenUnit.Flags.Home) != 0)
                    {
                        uint[] members = new uint[5];
                        int count = 0;
                        bool hasNonSeniorOccupant = false;

                        for (int slot = 0; slot < 5; slot++)
                        {
                            uint cid = unit.GetCitizen(slot);
                            if (cid == 0 || cid >= (uint)maxCitizens) continue;

                            Citizen c = citizenBuffer[cid];
                            if ((c.m_flags & Citizen.Flags.Created) == 0) continue;

                            members[count++] = cid;
                            if (!IsQualifyingSenior(c, seniorAgeThreshold, requireUnemployed))
                            {
                                hasNonSeniorOccupant = true;
                            }
                        }

                        if (count > 0 && hasNonSeniorOccupant)
                        {
                            ushort targetBuildingId = FindOpenNonTaggedHome(bm, dm, sourceBuildingId);
                            for (int m = 0; m < count; m++)
                            {
                                citizenBuffer[members[m]].SetHome(members[m], targetBuildingId, 0);
                            }
                        }
                    }

                    unitId = nextUnit;
                }
            }

            // Backfill open capacity with qualifying seniors
            while (!seniorPoolEmptyThisPass && HasSeniorCapacityInBuilding(buildingBuffer[sourceBuildingId], cm, seniorAgeThreshold, requireUnemployed, aggregateUnits, maxUnitsPerBuilding))
            {
                if (!PullQualifyingSeniorsIntoBuilding(
                    sourceBuildingId,
                    bm,
                    cm,
                    dm,
                    seniorAgeThreshold,
                    requireUnemployed,
                    aggregateUnits,
                    minSeniors,
                    maxSeniors,
                    maxUnitsPerBuilding))
                {
                    seniorPoolEmptyThisPass = true;
                }
            }

            // Re-lock any remaining unoccupied units (including units vacated by senior deaths) against vanilla immigration
            if (lockEmptyUnits)
            {
                uint unitId = firstUnitId;
                int guard = 0;

                while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
                {
                    CitizenUnit unit = unitBuffer[unitId];
                    uint nextUnit = unit.m_nextUnit;

                    if ((unit.m_flags & CitizenUnit.Flags.Home) != 0)
                    {
                        bool isEmpty = true;
                        for (int slot = 0; slot < 5; slot++)
                        {
                            uint cid = unit.GetCitizen(slot);
                            if (cid != 0 && cid < (uint)maxCitizens && (citizenBuffer[cid].m_flags & Citizen.Flags.Created) != 0)
                            {
                                isEmpty = false;
                                break;
                            }
                        }

                        if (isEmpty)
                        {
                            unitBuffer[unitId].m_flags &= ~CitizenUnit.Flags.Home;
                        }
                    }

                    unitId = nextUnit;
                }
            }
        }

        /// <summary>
        /// Summary of function: Scans all non-tagged residential buildings (low, high, and eco) from a rolling cursor to find qualifying
        /// seniors and places them into destinationBuildingId.
        /// Remarks, usage and other pertinent details: Moves only the qualifying seniors via PlaceSeniorsInBuilding so younger household members
        /// can remain in their original home without blocking senior egress.
        /// </summary>
        private bool PullQualifyingSeniorsIntoBuilding(
            ushort destinationBuildingId,
            BuildingManager bm,
            CitizenManager cm,
            DistrictManager dm,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int minSeniors,
            int maxSeniors,
            int maxUnitsPerBuilding)
        {
            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            Citizen[] citizenBuffer = cm.m_citizens.m_buffer;

            int maxBuildings = buildingBuffer.Length;
            int maxUnits = unitBuffer.Length;
            int maxCitizens = citizenBuffer.Length;

            if (maxBuildings <= 1 || destinationBuildingId == 0 || destinationBuildingId >= maxBuildings) return false;
            if (!HasSeniorCapacityInBuilding(buildingBuffer[destinationBuildingId], cm, seniorAgeThreshold, requireUnemployed, aggregateUnits, maxUnitsPerBuilding)) return false;

            if (_pullCursor < 1 || _pullCursor >= maxBuildings) _pullCursor = 1;
            ushort startCursor = _pullCursor;

            for (int offset = 0; offset < maxBuildings - 1; offset++)
            {
                int rawId = startCursor + offset;
                if (rawId >= maxBuildings) rawId = (rawId - maxBuildings) + 1;
                ushort candidateBuildingId = (ushort)rawId;

                if (candidateBuildingId == destinationBuildingId) continue;

                Building b = buildingBuffer[candidateBuildingId];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                BuildingInfo info = b.Info;
                if (info == null || info.m_class == null) continue;
                if (info.m_class.m_service != ItemClass.Service.Residential) continue;

                byte districtId = dm.GetDistrict(b.m_position);
                if (IsTaggedDistrict(districtId)) continue;

                uint unitId = b.m_citizenUnits;
                int guard = 0;

                while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
                {
                    CitizenUnit unit = unitBuffer[unitId];
                    uint nextUnit = unit.m_nextUnit;

                    if ((unit.m_flags & CitizenUnit.Flags.Home) != 0)
                    {
                        uint[] qualifyingSeniors = new uint[5];
                        int qualifyingCount = 0;

                        for (int slot = 0; slot < 5; slot++)
                        {
                            uint cid = unit.GetCitizen(slot);
                            if (cid == 0 || cid >= (uint)maxCitizens) continue;

                            Citizen c = citizenBuffer[cid];
                            if ((c.m_flags & Citizen.Flags.Created) == 0) continue;

                            if (IsQualifyingSenior(c, seniorAgeThreshold, requireUnemployed))
                            {
                                qualifyingSeniors[qualifyingCount++] = cid;
                            }
                        }

                        if (qualifyingCount >= minSeniors && qualifyingCount <= maxSeniors)
                        {
                            int moved = PlaceSeniorsInBuilding(
                                qualifyingSeniors,
                                qualifyingCount,
                                destinationBuildingId,
                                bm,
                                cm,
                                seniorAgeThreshold,
                                requireUnemployed,
                                aggregateUnits,
                                maxUnitsPerBuilding
                            );

                            if (moved > 0)
                            {
                                _pullCursor = (ushort)((candidateBuildingId + 1) >= maxBuildings ? 1 : candidateBuildingId + 1);
                                return true;
                            }
                        }
                    }

                    unitId = nextUnit;
                }
            }

            return false;
        }

        /// <summary>
        /// Summary of function: Finds an open residential home unit in any building outside tagged senior districts.
        /// Remarks, usage and other pertinent details: Uses the live building buffer length as its upper bound and returns 0 if no open
        /// non-tagged housing exists, allowing SetHome(cid, 0, 0) to cleanly evict the household.
        /// </summary>
        private ushort FindOpenNonTaggedHome(BuildingManager bm, DistrictManager dm, ushort excludeBuildingId)
        {
            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            int maxBuildings = buildingBuffer.Length;
            if (maxBuildings <= 1) return 0;

            if (_evictTargetCursor < 1 || _evictTargetCursor >= maxBuildings) _evictTargetCursor = 1;
            ushort startCursor = _evictTargetCursor;

            for (int offset = 0; offset < maxBuildings - 1; offset++)
            {
                int rawId = startCursor + offset;
                if (rawId >= maxBuildings) rawId = (rawId - maxBuildings) + 1;
                ushort id = (ushort)rawId;

                if (id == excludeBuildingId) continue;

                Building b = buildingBuffer[id];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                BuildingInfo info = b.Info;
                if (info == null || info.m_class == null || info.m_class.m_service != ItemClass.Service.Residential) continue;

                byte districtId = dm.GetDistrict(b.m_position);
                if (IsTaggedDistrict(districtId)) continue;

                if (b.GetEmptyCitizenUnit(CitizenUnit.Flags.Home) != 0)
                {
                    _evictTargetCursor = (ushort)((id + 1) >= maxBuildings ? 1 : id + 1);
                    return id;
                }
            }

            return 0;
        }

        /// <summary>
        /// Summary of function: Inspects each home CitizenUnit in a non-tagged residential building and relocates qualifying seniors
        /// into tagged senior districts or high-density failover housing.
        /// Remarks, usage and other pertinent details: Strictly prioritizes tagged senior districts across all residential source types;
        /// high-density failover is evaluated only after all tagged district buildings are full and only for low-density sources.
        /// </summary>
        private void ProcessBuildingUnits(
            ushort sourceBuildingId,
            uint firstUnitId,
            bool isSourceLowDensity,
            BuildingManager bm,
            CitizenManager cm,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int minSeniors,
            int maxSeniors,
            int maxUnitsPerBuilding,
            bool hasTaggedDistricts,
            bool fallbackHighDensity)
        {
            CitizenUnit[] unitBuffer = cm.m_units.m_buffer;
            Citizen[] citizenBuffer = cm.m_citizens.m_buffer;
            int maxUnits = unitBuffer.Length;
            int maxCitizens = citizenBuffer.Length;

            uint unitId = firstUnitId;
            int guard = 0;

            while (unitId != 0 && unitId < (uint)maxUnits && guard++ < maxUnitsPerBuilding)
            {
                CitizenUnit unit = unitBuffer[unitId];
                uint nextUnit = unit.m_nextUnit;

                if ((unit.m_flags & CitizenUnit.Flags.Home) != 0)
                {
                    uint[] qualifyingSeniors = new uint[5];
                    int qualifyingCount = 0;

                    for (int slot = 0; slot < 5; slot++)
                    {
                        uint cid = unit.GetCitizen(slot);
                        if (cid == 0 || cid >= (uint)maxCitizens) continue;

                        Citizen c = citizenBuffer[cid];
                        if ((c.m_flags & Citizen.Flags.Created) == 0) continue;

                        if (IsQualifyingSenior(c, seniorAgeThreshold, requireUnemployed))
                        {
                            qualifyingSeniors[qualifyingCount++] = cid;
                        }
                    }

                    if (qualifyingCount >= minSeniors && qualifyingCount <= maxSeniors)
                    {
                        bool allowHighDensityFallback = fallbackHighDensity && isSourceLowDensity;
                        ushort targetBuildingId = FindOpenSeniorHome(
                            bm,
                            cm,
                            sourceBuildingId,
                            hasTaggedDistricts,
                            allowHighDensityFallback,
                            seniorAgeThreshold,
                            requireUnemployed,
                            aggregateUnits,
                            maxUnitsPerBuilding
                        );

                        if (targetBuildingId != 0)
                        {
                            PlaceSeniorsInBuilding(
                                qualifyingSeniors,
                                qualifyingCount,
                                targetBuildingId,
                                bm,
                                cm,
                                seniorAgeThreshold,
                                requireUnemployed,
                                aggregateUnits,
                                maxUnitsPerBuilding
                            );
                        }
                    }
                }

                unitId = nextUnit;
            }
        }

        /// <summary>
        /// Summary of function: Finds a building with open senior capacity, strictly checking every building in tagged senior districts first
        /// before considering High-Density Residential failover.
        /// Remarks, usage and other pertinent details: Uses the pre-filtered _taggedBuildingIds cache so tagged districts always get first pick
        /// in O(N_tagged) time, falling over to non-tagged High-Density Residential only when every tagged building is full or none exist.
        /// </summary>
        private ushort FindOpenSeniorHome(
            BuildingManager bm,
            CitizenManager cm,
            ushort excludeBuildingId,
            bool hasTaggedDistricts,
            bool allowHighDensityFallback,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int maxUnitsPerBuilding)
        {
            if (hasTaggedDistricts && _taggedBuildingCount > 0)
            {
                ushort taggedMatch = FindOpenTaggedBuilding(
                    bm,
                    cm,
                    excludeBuildingId,
                    seniorAgeThreshold,
                    requireUnemployed,
                    aggregateUnits,
                    maxUnitsPerBuilding
                );
                if (taggedMatch != 0)
                {
                    return taggedMatch;
                }
            }

            if (allowHighDensityFallback)
            {
                return FindOpenHighDensityHome(
                    bm,
                    cm,
                    excludeBuildingId,
                    seniorAgeThreshold,
                    requireUnemployed,
                    aggregateUnits,
                    maxUnitsPerBuilding
                );
            }

            return 0;
        }

        /// <summary>
        /// Summary of function: Checks the cached list of residential buildings inside tagged senior districts for open senior capacity.
        /// Remarks, usage and other pertinent details: Keeps _taggedTargetIndex pinned to the current building while aggregation is enabled
        /// until it reaches 100% capacity, or advances round-robin when aggregation is disabled.
        /// </summary>
        private ushort FindOpenTaggedBuilding(
            BuildingManager bm,
            CitizenManager cm,
            ushort excludeBuildingId,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int maxUnitsPerBuilding)
        {
            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            int maxBuildings = buildingBuffer.Length;
            if (_taggedBuildingCount <= 0) return 0;

            if (_taggedTargetIndex < 0 || _taggedTargetIndex >= _taggedBuildingCount)
            {
                _taggedTargetIndex = 0;
            }

            for (int offset = 0; offset < _taggedBuildingCount; offset++)
            {
                int idx = (_taggedTargetIndex + offset) % _taggedBuildingCount;
                ushort id = _taggedBuildingIds[idx];

                if (id == 0 || id >= maxBuildings || id == excludeBuildingId) continue;

                Building b = buildingBuffer[id];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                if (HasSeniorCapacityInBuilding(b, cm, seniorAgeThreshold, requireUnemployed, aggregateUnits, maxUnitsPerBuilding))
                {
                    _taggedTargetIndex = aggregateUnits ? idx : (idx + 1) % _taggedBuildingCount;
                    return id;
                }
            }

            return 0;
        }

        /// <summary>
        /// Summary of function: Scans the building buffer from a rolling cursor for a High-Density Residential building outside tagged districts
        /// that has open senior capacity.
        /// Remarks, usage and other pertinent details: Invoked only when every tagged senior district building is at full capacity.
        /// </summary>
        private ushort FindOpenHighDensityHome(
            BuildingManager bm,
            CitizenManager cm,
            ushort excludeBuildingId,
            int seniorAgeThreshold,
            bool requireUnemployed,
            bool aggregateUnits,
            int maxUnitsPerBuilding)
        {
            Building[] buildingBuffer = bm.m_buildings.m_buffer;
            int maxBuildings = buildingBuffer.Length;
            if (maxBuildings <= 1) return 0;

            if (_highDensityCursor < 1 || _highDensityCursor >= maxBuildings) _highDensityCursor = 1;
            ushort startCursor = _highDensityCursor;

            for (int offset = 0; offset < maxBuildings - 1; offset++)
            {
                int rawId = startCursor + offset;
                if (rawId >= maxBuildings) rawId = (rawId - maxBuildings) + 1;
                ushort id = (ushort)rawId;

                if (id == excludeBuildingId) continue;

                Building b = buildingBuffer[id];
                if ((b.m_flags & Building.Flags.Created) == 0) continue;
                if ((b.m_flags & (Building.Flags.Abandoned | Building.Flags.BurnedDown | Building.Flags.Deleted)) != 0) continue;

                BuildingInfo info = b.Info;
                if (info == null || info.m_class == null || info.m_class.m_service != ItemClass.Service.Residential) continue;
                if (!IsHighDensityResidential(info.m_class.m_subService)) continue;

                if (HasSeniorCapacityInBuilding(b, cm, seniorAgeThreshold, requireUnemployed, aggregateUnits, maxUnitsPerBuilding))
                {
                    _highDensityCursor = aggregateUnits ? id : (ushort)((id + 1) >= maxBuildings ? 1 : id + 1);
                    return id;
                }
            }

            return 0;
        }
    }
}


// EOF