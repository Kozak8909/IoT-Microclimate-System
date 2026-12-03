# Business Context: Exotic Environment Automated Monitoring System

## 1. Business Overview & Problem Statement
Maintaining exotic flora, reptiles, amphibians, and invertebrates—whether in a zoo exhibit, botanical greenhouse, or private collection—requires strict microclimate stability. Many species tolerate only narrow temperature, humidity, and lighting bands; a single afternoon of a failed heater, an empty misting reservoir, or an accidental heatwave can cause irreversible biological harm or the loss of rare, high-value specimens.

Currently, keepers rely on either manual checks and basic analog timers (which cannot react to sudden environmental shifts or report failures remotely) or fragmented single-purpose controllers that lack centralized visibility and historical logging.

This project provides a cloud-connected IoT monitoring and automation platform that continuously preserves species-specific microclimates, enforces fail-safe autonomous operation at the enclosure level, stores verifiable climate history in the cloud, and alerts keepers immediately when intervention is needed.

## 2. Target Users & Personas
* **Private Collector / Hobbyist:** Manages 1–10 home terrariums or rare plant cabinets; needs peace of mind while away at work or traveling, plus simple preset switching when onboarding new species.
* **Zoo Keeper / Botanical Technician:** Oversees dozens of specialized habitats; needs centralized monitoring, rapid anomaly alerts, fail-safe manual overrides during maintenance, and accurate environmental logs for animal welfare compliance.
* **Facility Manager / Operations Lead:** Reviews long-term environmental trends, equipment reliability (heaters, misters, UV lamps), and cloud operating costs across multiple enclosures.

## 3. Core Use Cases

### UC-1: Automated Microclimate Preservation (Circadian Control)
The system continuously measures temperature, air humidity, substrate moisture, light/UV levels, and misting reservoir status. Using the enclosure's assigned day/night preset, the device autonomously regulates heating, misting, lighting, and ventilation within safe hysteresis bands—continuing uninterrupted even if cloud connectivity is temporarily lost.

### UC-2: Multi-Environment Preset Management
Keepers create, update, and reuse habitat profiles (e.g., *Tropical Dart Frog Vivarium*, *Arid Desert Reptile*, *Highland Cloud-Forest Orchid*) defining day/night targets, lighting schedules, and safety limits. Assigning a preset via the REST API synchronizes the new target parameters directly to the target enclosure's device.

### UC-3: Emergency Alerting & Fault Detection
The backend analyzes incoming telemetry and device heartbeats to detect and dispatch prioritized alerts for:
* Out-of-range temperature or humidity conditions.
* Low water reservoir levels (preventing dry-pump damage).
* Offline / unresponsive devices (missing telemetry heartbeat).
* Suspected hardware faults (e.g., heater active with falling temperature, or misting triggered with no humidity increase).

### UC-4: Fail-Safe Manual Override
During feeding, enclosure cleaning, or unexpected weather events, an authorized user sends a direct cloud-to-device command to manually trigger misting, toggle ventilation, or pause heating. Hard safety interlocks automatically cap override duration and block lethal temperature targets.

### UC-5: Historical Telemetry Archiving & Auditing
All raw environmental readings are continuously archived in cloud storage (Azure Blob Storage) partitioned by device and date. Keepers and zoo staff query historical records to diagnose specimen health issues, optimize habitat presets, or satisfy institutional welfare audits.

## 4. User Stories
* **US-01 (24/7 Automated Care):** As a **keeper**, I want each enclosure to automatically maintain the right temperature, humidity, and lighting 24/7—even if the internet connection drops—so that my animals and plants stay safe day and night without constant manual checks.
* **US-02 (24/7 Monitoring & Instant Alerts):** As a **keeper**, I want to check enclosure conditions anytime and receive an immediate warning if levels become unsafe, the water tank runs low, the connection is lost, or a heater stops working, so that I can fix problems before any specimen is harmed.
* **US-03 (Simple Species Presets):** As a **keeper**, I want to save and reuse ready-made day/night environment presets for different species, so that I can set up a new habitat or adjust for seasonal changes without re-entering every setting by hand.
* **US-04 (Safe Manual Control):** As a **keeper**, I want to manually turn on misting, ventilation, or heating whenever needed—with built-in safety limits—so that I can handle cleaning, feeding, or unexpected weather without risking flooding or overheating the enclosure.
* **US-05 (Care History & Maintenance Tracking):** As a **zoo manager**, I want to look back at past temperature and humidity history for any enclosure, so that I can spot wear-and-tear on equipment early, investigate specimen health issues, and maintain accurate welfare records..

## 5. Business Value & Success Metrics
* **Specimen Safety:** Eliminates single points of failure through offline device autonomy, safety interlocks, and hardware-fault detection.
* **Operational Efficiency:** Reduces routine manual inspection time for multi-enclosure keepers and scales cleanly from a single home terrarium to commercial zoo/breeder deployments.
* **Cost-Effective Compliance:** Uses tiered cloud storage (Azure Blob Storage) to retain long-term environmental audit logs at minimal monthly cost.