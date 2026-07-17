# Versus Multiplayer Shooter
<p align="center">
  A multiplayer third-person shooter prototype built with Unity and FishNet.
  <br><br>
  <img src="Media/VersusMultiplayerShooter_Page.png" width="480">
</p>

## Overview
This project is a multiplayer third-person shooter prototype developed with a team of 2 members during the Industrial Training course. The project aims to explore the design and implementation of a competitive team-based action game in networking environment.

Inspired by tactical shooters, the project combines objective-based gameplay with a unique world-teleporting mechanic. The game concept features two opposing teams with distinct objectives: one team attacks and plants an objective while the other defends and attempts to stop or reverse the objective. Players are intended to earn in-game currency to purchase weapons and abilities between rounds. To distingush from other tactical shooters, the project introduces the concept of teleporting between two nearly identical worlds, creating additional strategic possibilities during the gameplay.

Due to the internship timeframe, development focused on establishing the project's technical foundation rather than completing and enriching the full gameplay loop. The implemented prototype includes multiplayer networking, player synchronization, weapon handling, combat mechanics, health management, respawning and world switching. These systems provide the core framework required for expanding the project into a complete multiplayer experience.

## Role
Working as **game programmer**, both of us collaborated across these gameplay systems to complete the prototype as the development progressed. My primary contributions included:

- **Weapon behaviour system** - Developed the core weapon behaviours from a base weapon system draft.
- **Aiming visualization** - Implemented and configured character aiming and third-person cinemachine camera.
- **Stat and state system integration** - Integrated and refined reusable stat and state framework.
- **Combat state system** - Designed the combat state machine for aiming and reloading behaviours.
- **Server-authorative combat behaviour** - Collaborated to authorize the combat behaviours over server.
- **Visual synchronization** - Synchronized and refined the shooting visual and character aiming.
- **Object pooling system** - Implementated custom object pooling system for object reusability such as bullet.

My teammate primary handled the multiplyer networking (includes server setup, client connections and synchronziation), player equipment design, player teleporting and basic UI for gameplay.

## Gameplay Feature
- **Multiplayer Combat** - Players can join multiplayer sessions and engage in third-person combat with synchronized player actions.
- **Classic shooting mechanics** - Players can equip, drop, pick up, aim, fire, and reload weapons during the gameplay.
- **Free-for-all combat** - Players can damage opponents, take damage, die and respawn during the session.
- **World teleporting** - Players can teleport between two parallel versions of the map with a cooldown to create more combat strategies.

## Technical Feature

### Third-person aiming


### Modular stat system
A reusable framework for managing gameplay attributes. Enhanced architecture from the <a href="https://github.com/YongKang03/tower-defense-template">Tower Defense Template</a> project.

Developed a `StatManager` that stores multiple `Stat` with a configurable list through a common interface. Each `Stat` owns a `StatType` enum and `StatData` ScriptableObject to represent their uniqueness. Each stat gets their properties defined in the Unity Inspector, while configuration values are stored separately using `StatData`. `StatManager` exposes these stats to other classes with encapsulation.

<br>

Refinement:<br><br>
Instead of relying on predefined stat implementations, `StatManager` now manages a configurable collection of `Stat` objects. Each entry in `StatManager` now can be manually paired with a `StatType` and its corresponding `StatData` instead of hardcoded stats, making the relationship between runtime stats and their configuration assets explicit. `Stat` has its abstract implementation removed to reduce unnecessary complexity. These provide a cleaner Inspector workflow, simplifies the process of adding new stats and improves the maintainability and scalability of the overall framework.

Advantage:
- Supports adding new stat types without modifying existing systems.
- Separates runtime values from configurable data.
- Allows UI and gameplay systems to access stats through a unified interface.

<p align="center">
  <br>
  <img src="Media/VersusMultiplayerShooter_Stat_Architecture.png" width="480">
  <br>
  The architecture of the <code>Stat</code>.
  <br><br>
</p>

### Combat state machine
A reusable framework for controlling gameplay behaviours without hardcoding state transitions for individual game objects. Enhanced architecture from the <a href="https://github.com/YongKang03/tower-defense-template">Tower Defense Template</a> project.

Implemented a `StateMachine` architecture that supports and scales with states and entities. Individual states are created as `StateSO` ScriptableObject containing configurable enter, update and exit behaviours. Every enter, update and exit behaviours are defined as `StateBehaviourSO` ScriptableObject where they run a specific behaviour from a defined state manager. State transitions are evaluated through reusable `TransitionSO` objects during the update behaviours, which contains a `ConditionGroupSO` that runs multiple `ConditionSO` and return the desired boolean output from each of them, the logical operator (AND/OR) that determines the transition result from the conditions evaluation and the new `StateSO` to switch to. `EventSO` ScriptableObject is used to represent an event that can be invoked later for others in the `StateSO` behaviours using `InvokeEventSO` (`EventSO` and `InvokeEventSO` are SO-driven concept, they can be expanded to handle different type of events such as void or interface-based events). Each behaviour can be configured directly in the Unity Inspector after the required methods are defined, allowing state logic to be adjusted without modifying source code.

<br>

Refinement:<br><br>


Advantage:
- Generic implementation reusable across different entity types.
- ScriptableObject-driven workflow reduces duplicated code.
- Behaviours and transitions can be composed through the Unity Inspector.
- Encourages separation between state logic and gameplay objects.

<p align="center">
  <br>
  <img src="Media/VersusMultiplayerShooter_StateMachine_Architecture.png" width="960">
  <br>
  The architecture of the <code>StateMachine</code>.
  <br><br>
  
  <img src="Media/VersusMultiplayerShooter_StateMachine_RuntimeFlow.png" width="960">
  <br>
  The runtime flow of the <code>StateMachine</code>.
  <br><br>
</p>

### Object pooling


## Technology
- **Unity** – Core game engine used for developing the game archtiecture and systems.
- **C#** – Primary programming language for gameplay mechanics and systems.
- **FishNet** - Networking solution of multiplayer session.
- **Microsoft Visual Studio** – IDE used for scripting and debugging.
- **GitHub + GitHub Desktop** - Version control and work merging for the project.

## Media

