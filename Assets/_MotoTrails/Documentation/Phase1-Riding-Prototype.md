# Moto Trails — Phase 1 Riding Prototype

Project baseline: Unity 6.3.23f1, URP, Input System package.

## Included

- Reusable `BikeSpecification` ScriptableObject for per-bike tuning.
- Rigidbody-based arcade riding prototype.
- Keyboard input for Editor testing.
- Hold-style UI input component for mobile controls.
- Ground raycast, speed reporting, braking, steering and visual lean.

This is a first playable foundation, not a finished realistic motorcycle simulation. It does not yet implement wheel/suspension simulation, tire grip curves, countersteering, gears, a camera rig, a garage, a map, or production UI.

## Quick setup in Unity

1. Open the project with Unity 6.3.23f1 and let the editor compile scripts.
2. Create a motorcycle root GameObject. Add a Rigidbody and a non-trigger collider sized to the bike. Keep the collider separate from the visible mesh if practical.
3. Add `BikeInputReader` and `BikeController` to the root.
4. Create a child for the visible motorcycle model and assign it to `Visual Root`.
5. Create a child Transform near the underside of the bike and assign it to `Ground Probe`. Set `Ground Check Distance` so the ray reaches the road while the bike is resting on it.
6. Create a Bike Specification via Assets > Create > Moto Trails > Bikes > Bike Specification and assign it to the controller.
7. Add a plane or road with a non-trigger collider on a layer included in Ground Layers.
8. Press Play. Use W/Up to accelerate, S/Down to brake, and A/D or Left/Right to steer.

## Mobile controls

1. Create a Canvas with an EventSystem (Unity UI).
2. Add four UI Buttons or Images with raycast targets enabled.
3. Add `BikeHoldButton` to each control object.
4. Assign the same `BikeInputReader` and select Throttle, Brake, SteerLeft or SteerRight.
5. The component handles pointer down, pointer up, pointer exit and disable so a held control is released safely.

## Prototype limitations / next milestone

The controller uses Rigidbody forces and visual lean. It is intentionally an accessible arcade baseline for validating the project structure and touch controls. Before presenting the game as a realistic motorcycle experience, replace/extend the movement model with a tested wheel-contact, suspension, traction and lean-stability system. Test tuning on target Android devices.
