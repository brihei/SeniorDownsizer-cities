# Senior Downsizer (Cities: Skylines)

A lightweight, zero-dependency mod for *Cities: Skylines* that relocates senior citizens out of general residential zones into `[Senior]`-tagged retirement districts—or optionally into open high-density apartments—freeing up family homes for incoming workers, students, and younger households without population loss.

---

## Why This Mod Exists

While watching a city run, population and workforce numbers tend to wax and wane in steep generational waves. Single-family and standard residential units often remain locked up by aging senior households long after their kids have grown up and moved out, leaving younger working families starved for housing and starving commercial and industrial zones of workers.

The concept behind **Senior Downsizer** is simple and mirrors real life: as Cims age, the kids leave the nest. Once a household reaches retirement age, they no longer need a full family home, so they downsize and move into senior housing—opening those family homes back up for the next generation.

---

## How It Works

The mod periodically scans residential buildings on the simulation thread for units containing a configured minimum and maximum number of qualifying seniors:

* **Primary Move (`[Senior]` Districts):** Qualifying seniors relocate into a designated `[Senior]` district—grouping into shared 5-slot senior units if enabled—while remaining unoccupied units stay locked against standard vanilla residential immigration.
* **High-Density Failover:** If no `[Senior]` districts exist or all tagged districts are full (and failover is enabled), seniors in low-density homes move into open high-density apartments instead.
* **Neighborhood Recycling:** Extracting seniors from standard family homes opens full residential units back up for incoming working-age families and children, keeping the generational cycle moving.

---

## Gameplay & Generational Effects

Relocating seniors into dedicated housing districts reshapes how residential demand, workforce turnover, and demographic waves move through a city over time. While initial shifts happen quickly, both positive effects and trade-offs emerge as the city stabilizes:

### Positive Effects
* **Continuous Family Housing Turnover:** Moving solo or couple seniors out of standard residential zones frees up full 5-slot family homes across the map, allowing incoming working-age families with children to backfill existing neighborhoods without requiring constant new residential zoning.
* **Sustained Workforce Replenishment:** By recycling single-family and high-density housing continuously, neighborhoods maintain a steady inflow of young adults and children rather than stagnating behind aging, retired households.
* **Isolated End-of-Life Waves:** Consolidating seniors into dedicated districts contains mortality cycles within planned zones, protecting general suburban and high-density neighborhoods from widespread abandonment cascades during death waves.
* **Efficient High-Density Housing Utilization:** Grouping up to five seniors per residential unit maximizes housing efficiency per building footprint while keeping vacant slots reserved for incoming retirees.
* **Balanced "Town-Sized" Neighborhood Scaling (~4,000 Seniors):** Keeping individual senior districts around ~4,000 residents allows local clinics, eldercare facilities, and crematoriums to absorb natural aging cycles smoothly without needing massive, city-scale service complexes.

### Negative Effects & Trade-Offs
* **Concentrated Healthcare & Deathcare Demand:** Because every resident in a senior district is in the late-life stage, these districts generate significantly higher ambulance and hearse dispatch volume per capita than mixed-age neighborhoods.
* **Heavy Emergency Vehicle Traffic:** Once an initial senior cohort reaches its mortality window—or if a single district grows much larger than ~4,000 residents—ambulances and hearses run nearly non-stop, creating localized traffic bottlenecks near hospitals, eldercare centers, and crematoriums.
* **Downstream Education Surge Waves:** Rapidly unlocking family housing across the city triggers large incoming waves of children that move through elementary schools, high schools, and universities in lockstep, requiring proactive school capacity planning before those cohorts enter the workforce.
* **Zero-Workforce District Footprint:** Senior districts contribute virtually no active workers to local commercial or industrial zones while still requiring full municipal coverage for healthcare, deathcare, garbage, fire, and police.
* **Delayed Initial Turnover Under Extended Lifespans:** When paired with extended citizen lifespan mods and high healthcare coverage, early mortality slows to a gradual trickle until the oldest incoming wave reaches the upper end of its age curve.

---

## Setting Up a Senior District

Planning a senior district works much like planning any other neighborhood—a solid road grid and core municipal services—with a few practical adjustments for an all-senior population:

1. **Paint & Tag the District:** Paint a district over any residential neighborhood or apartment complex and add `[Senior]` anywhere in its name (e.g., `Sunset Acres [Senior]`).
2. **Prioritize Medical & Deathcare Coverage:** Because retirees do not commute to jobs or schools, your primary infrastructure focus is **clinics/hospitals, eldercare centers, and crematoriums/cemeteries** (alongside standard fire, police, and garbage coverage).
3. **Keep Road Access Clear for Emergency Vehicles:** Ensure direct, uncongested road connections into and out of the district so ambulances and hearses do not gridlock intersections during mortality waves.
4. **Target ~4,000 Residents per District:** For larger cities, create multiple town-sized `[Senior]` districts (~4,000 residents each) spread across separate road networks rather than one massive retirement mega-district.

---

## Features & Mod Settings

Configure all thresholds and simulation behavior in-game under **Options → Mod Settings → Senior Downsizer** (saved automatically to `SeniorDownsizer.cgs`):

### General
* **Enable Household Relocation** *(Default: `On`)* — Master toggle for senior relocation; turning it off restores all mod-locked units back to normal vanilla immigration.
* **Fail Over to High-Density Residential When Tagged Districts Are Full** *(Default: `On`)* — Allows seniors in low-density homes to move into open high-density apartments when no `[Senior]` district capacity is available.
* **Relocate or Evict Non-Senior Households From Tagged Districts** *(Default: `On`)* — Moves non-senior households out of `[Senior]` districts into open housing elsewhere and backfills those units with qualifying seniors.
* **Lock Empty Units in Tagged Districts Against Vanilla Immigration** *(Default: `On`)* — Reserves empty slots in `[Senior]` districts exclusively for incoming seniors so regular immigration cannot claim them between scans or after Cim deaths.
* **Aggregate Single Seniors Into Shared Units (Up to 5 Per Unit)** *(Default: `On`)* — Combines solo and couple seniors into shared 5-slot units inside target buildings instead of leaving single-occupant apartments.
* **Require Seniors to Have No Active Workplace Before Moving** *(Default: `Off`)* — Optionally restricts relocation to seniors who no longer hold an active workplace.
* **Target District Name Tag** *(Default: `[Senior]`)* — Customizes the text tag used to identify senior districts.

### Demographic & Simulation Tuning
* **Senior Age Threshold** *(Default: `180` / ~60 in-game years — Vanilla Senior)* — Sets the minimum Cim age required to qualify for relocation (`150` to `240`).
* **Minimum Qualifying Seniors in Unit** *(Default: `1`)* — Minimum number of qualifying seniors in a residential unit required to trigger relocation (`1` to `10`).
* **Maximum Qualifying Seniors in Unit** *(Default: `5`)* — Maximum number of qualifying seniors in a residential unit eligible for relocation (`1` to `10`).
* **Scan Interval in Seconds** *(Default: `3`)* — Controls how often the simulation thread runs a relocation pass (`0` = every frame; `> 0` runs on `3s` steps plus a ~100ms frame offset).
* **Buildings Scanned Per Active Pass** *(Default: `256`)* — Number of residential buildings inspected per scan pass (`1` to `65535`).

### Advanced Settings
* **Max Units Scanned Per Building** *(Default: `64`, Range: `1–4096`)* — Upper cap on `CitizenUnit` links traversed per building (increase if using ultra-high-capacity custom RICO assets).

---

## Installation & Usage

1. Subscribe on the Steam Workshop or place `SeniorDownsizer.dll` inside your local *Cities: Skylines* `Mods\SeniorDownsizer\` folder.
2. Launch the game and enable **Senior Downsizer** in **Content Manager → Mods**.
3. Load a city, add `[Senior]` to one or more district names, and adjust settings under **Options → Mod Settings → Senior Downsizer** as desired.

---

## Compatibility

* **Zero Dependencies:** Built purely against standard `ICities` and `ColossalFramework` APIs—no Harmony or external libraries required.
* **Save-Safe:** Safe to enable, disable, or remove mid-save. Removing a `[Senior]` tag or disabling the mod automatically unlocks vacant units so buildings return cleanly to standard vanilla behavior.
* **Mod & DLC Support:** Compatible with vanilla *Cities: Skylines*, *Green Cities* eco-residential zones, *Realistic Population*, and *81 Tiles* (all building, unit, citizen, and district buffers are bounds-checked dynamically against live manager arrays).

---
 
## License

This project is licensed under the MIT License.