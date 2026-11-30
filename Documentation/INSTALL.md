# Install in another world

1. Back up your target Unity project. Use a VRChat Worlds project with Unity2022.3.22f1 and SDK3.10.6, the versions tested for this release. UdonSharp is included in the Worlds SDK. This is a Built-in Render Pipeline / Windows PC release.
2. Download **NeuraCinemaPlayer-1.0.1.unitypackage** from the player repository's Releases and import it through **Assets > Import Package > Custom Package**. Keep all selected dependencies.
3. Choose **Tools > Neura Cinema > Add Player to Current Scene**. The installer adds the complete prefab and an EventSystem if one is absent. It selects an existing player instead of duplicating it.
4. Move/rotate/uniformly scale the **Neura Cinema Player** root to place it in your room. The pivot is the screen centre. Keep its internal children together. Subtitle controls and video controls are already wired.
5. Choose **Tools > Neura Cinema > Validate Player Setup**, then build/test your world using the VRChat SDK. Keep your own world descriptor, spawn points, lighting and upload identity. The reusable prefab includes none of those.

If USharpVideo is already installed, back up first and avoid keeping two independent copies of its scripts. This package includes the MIT USharpVideo base at the original asset paths. The import may update matching assets. Use one active Neura Cinema Player per scene; multiple F11 listeners/player controllers are not supported by this release.

You may alternatively drag `Assets/NeuraCinema/Prefabs/NeuraCinemaPlayer.prefab` into the Hierarchy; ensure there is exactly one active EventSystem. Do not move the world-space UI to Unity's UI layer: VRChat interaction uses the Default layer, VRCUiShape, collider and GraphicRaycaster already configured in the prefab.

If the SDK packages are missing in a cloned project, let the official VRChat Package Resolver restore the pinned VPM dependencies, or add the project in Creator Companion and restore them there. SDK binaries and editor caches are excluded from the public source archive.
