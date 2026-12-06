# Truck Pickup Game

A minimal Unity project with a drivable truck and balls it can pick up into its bed.

## How to open

1. Open Unity Hub.
2. Click **Open** (or **Add**) and select this `TruckPickupGame` folder.
3. Open the scene at `Assets/Scenes/Main.unity`.
4. Press **Play**.

## Scenes

- `Assets/Scenes/Main.unity` — original version: balls teleport into the truck bed when the truck gets close (Space drops them)
- `Assets/Scenes/PhysicsTruck.unity` — physics version: a bigger box truck with real colliders; balls are dynamic rigidbodies that roll and get scooped into the open box bed

## Controls

- **W / S** or **Up / Down arrows** — drive forward and backward
- **A / D** or **Left / Right arrows** — steer

## How it works

- The **Truck** (red, with cab, bed, and four wheels) is moved by `TruckController.cs`.
- Five yellow **balls** sit in a row on the side of the road (`x = 4.5`).
- Each ball has `BallPickup.cs`: when the truck's `StorageAnchor` (above the bed at the back of the truck) comes within `pickupRadius`, the ball is parented to the anchor and stacked in the truck bed.

## Files

- `Assets/Scenes/Main.unity` — the scene
- `Assets/Scripts/TruckController.cs` — truck movement
- `Assets/Scripts/BallPickup.cs` — ball pickup/storage
- `Assets/Materials/` — colors for truck, wheels, balls, ground
