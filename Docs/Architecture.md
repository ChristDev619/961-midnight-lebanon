# Runtime boundaries

Each area builds as its own assembly. The boot scene has one composition root, one camera and one listener. GameBoot creates a new in-memory session on every launch. There is no save migration or player account at this stage.

| Area | Responsibility in Phase 0 |
| --- | --- |
| Rules | Map the two quality indices to frame targets and define the 60 Hz simulation step. Plain C#. |
| Flow | Own the title state, peak touch count and interruption count. Plain C#. |
| Simulation | Apply the fixed timestep independently of the chosen display rate. |
| Infrastructure | Combine application pause and focus notifications and restore the frame cap on resume. |
| Presentation | Display the original title and camera-space canvas. Read touch data, scale to the safe area and show live measurements. |
| Bootstrap | Compose the session, clock, platform and view from the scene. |
| Editor | Create URP assets through Unity, verify settings and build development players. |
| EditMode and PlayMode | Test project configuration, pure logic, scene loading, button behavior and lifecycle events. |

Coast 30 uses 0.8 render scale, a 28 m shadow limit and no MSAA. Coast 60 uses full scale, 50 m and 2x MSAA. Mobile starts at Coast 30. Desktop starts at Coast 60. Both use Forward rendering and a fixed 60 Hz timestep. These are starting values for profiling.

Layers 8 through 11 reserve Road, Vehicle, Barrier and Trigger. Collision rules and handling will be defined with the vehicle prototype. The scene has no active WheelColliders, track, race timing, traffic, or streaming.
