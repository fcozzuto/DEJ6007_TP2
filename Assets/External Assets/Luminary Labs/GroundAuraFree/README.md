# Ground Aura Free

A collection of looping ground aura effects built with Unity's native Particle System.

## Contents

- 10 color variants of the Default ground aura, plus its base prefab.
- Particle materials and texture resolutions in the GroundAura_Materials and GroundAura_Textures folders.
- A showcase scene: GroundAura_Demo.unity.

## Installation and use

1. Create or open a URP project. The authoring baseline is Unity 6000.3.28f1 with Universal RP 17.3.0.
2. Import this edition's package into Assets/Luminary Labs/GroundAuraFree. No other Ground Aura edition or private Nexus package is needed by the shipped content.
3. Open GroundAura_Demo.unity and enter Play mode to review the particle effects.
4. Drag a prefab from GroundAura_Prefabs/ into your scene. Place the root at the desired ground position.
5. Customize the Particle System modules (start color, size, lifetime, emission and shape) or create a prefab variant. Adjust the local URP particle material for a different texture or blend appearance. Keep a material assigned for any enabled trails.

## Compatibility

URP is the intended default. The particle effects use the URP Particles/Unlit shader and native Particle Systems; VFX Graph is not an intended requirement. Legacy/mobile materials are included for manual adaptation only. Built-in, HDRP, other Unity versions and specific devices are not certified by this release repair. No custom Editor scripts or network dependencies are shipped in this folder.

## Source repair notes

- Preserved existing effect families, color variants, texture files and prefab identities.
- Repaired particle material and texture assignments for URP and independent installation.
- Replaced private demo movement with a static overview; the showcase does not require external movement or audio assets.

## Release verification

Before submission, import this edition alone in a clean URP project, run Asset Store Tools validation, inspect the Console, open and play the demo scene, and instantiate every prefab. Test both editions together for GUID conflicts. Export only the intended edition and its declared dependencies. Native import, playback and validator results must be recorded for the exact package; source inspection is not a substitute.
