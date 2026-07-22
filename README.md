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

### Stat
A reusable framework for managing gameplay attributes. Enhanced architecture from the <a href="https://github.com/YongKang03/tower-defense-template#stat">Tower Defense Template</a> project.

Developed a `StatManager` that stores multiple `Stat` with a configurable list through a common interface. Each `Stat` owns a `StatType` enum and `StatData` ScriptableObject to represent their uniqueness. Each stat gets their properties defined in the Unity Inspector, while configuration values are stored separately using `StatData`. `StatManager` exposes these stats to other classes with encapsulation.

<br>

Refinement:<br><br>
Instead of relying on predefined stat implementations, `StatManager` now manages a configurable collection of `Stat` objects. Each entry in `StatManager` now can be manually paired with a `StatType` and its corresponding `StatData` instead of hardcoded stats, making the relationship between runtime stats and their configuration assets explicit. `Stat` has its abstract implementation removed to reduce unnecessary complexity. These provide a cleaner Inspector workflow, simplify the process of adding new stats and improve the maintainability and scalability of the overall framework.

Advantage:
- Provides a centralized system for managing different stat types with Inspector-based configuration.
- Generic implementation supports reusability and scalability across different gameplay entity types.
- Separates runtime stat logic from configurable data using ScriptableObjects.
- Allows gameplay and UI systems to access stats through a unified interface.

<p align="center">
  <br>
  <img src="Media/VersusMultiplayerShooter_Stat_Architecture.png" width="480">
  <br>
  The architecture of the <code>Stat</code>.
  <br><br>

  <img src="Media/VersusMultiplayerShooter_StatManager.png" width="480">
  <br>
  The example of <code>StatManager</code> in Unity Inspector.
</p>

### State machine
A reusable framework for controlling gameplay behaviours without hardcoding state transitions for individual game objects. Enhanced architecture from the <a href="https://github.com/YongKang03/tower-defense-template#state-machine">Tower Defense Template</a> project.

Implemented a `StateMachine<TContext, TStateTpye>` architecture that supports and scales with `StateSO` and entities, and `StateManager`[^1] that manages a configurable list of `StateDictionary`[^1]. `StateDictionary` stores a `StateType`[^1] enum and `StateSO` to define each state through `StateManager`. `StateMachine<TContext, TStateTpye>` holds a generic entity and `StateType`, allowing each `StateSO` to be exposed to other classes with `StateManager`. Individual states are created as `StateSO` ScriptableObject containing configurable enter, update and exit behaviours. Every enter, update and exit behaviours are defined as `StateBehaviourSO` ScriptableObject where they run a specific behaviour from a defined state manager. State transitions are evaluated through reusable `TransitionSO` objects during the update behaviours, which contains a `ConditionGroupSO` that runs multiple `ConditionSO` boolean method and return the desired boolean output from each of condition, the logical operator (AND/OR) that determines the transition result from the condition evaluations and the new `StateSO` to switch to. `EventSO`[^2] ScriptableObject is used to represent an event that can be invoked later for others in the `StateSO` behaviours using `InvokeEventSO`[^2]. Each behaviour can be configured directly in the Unity Inspector after the required methods are defined, allowing state logic to be adjusted without modifying source code.

[^1]: The diagrams and descriptions use the generic terms (`StateManager`, `StateType`, `StateDictionary`) to illustrate the reusable architecture. The project uses different naming convention (`CombatStateManager`, `CombatStateType`, `CombatStateDictionary`) to describe specific implementations.
[^2]: The diagrams and descriptions use the generic terms (`EventSO`, `InvokeEventSO`) to illustrate the ScriptableObject-driven event concepts. The current implementation demonstrates a basic void event, but the architecture can be expanded to support different event types as required.

<br>

Refinement:<br><br>
Instead of relying on predefined state implementations, `StateManager` now manages a configurable collection of `StateSO`. Each entry in `StateManager` now can be manually paired with a `StateType` and its corresponding `StateSO` instead of hardcoded states, making the relationship between runtime states and their configuration assets explicit. `StateMachine<TContext, TStateTpye>` and `StateSO` now implement a generic architecture to be reused across different entity types. The current state of the `StateManager` can be exposed to other classes with the implementation of `StateType`. The `TransitionSO` can handle multiple condition checkings with `ConditionGroupSO` instead of `ConditionSO` to evaluate more complex gameplay behaviours. These provide a cleaner Inspector workflow, simplify the process of adding new states and improve the maintainability and scalability of the overall framework.

Advantage:
- Provides a centralized system for managing different state types with Inspector-based configuration.
- Generic implementation supports reusability and scalability across different gameplay entity types.
- Provides a reusable state workflow that separates state logic from gameplay entities.
- ScriptableObject-driven workflow reduces duplicated code.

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

  <img src="Media/VersusMultiplayerShooter_StateManagerExample.png" width="480">
  <br>
  The example of the <code>StateManager</code> in Unity Inspector.
  <br><br>

  <img src="Media/VersusMultiplayerShooter_StateSOExample.png" width="480">
  <br>
  The example of the <code>StateSO</code> in Unity Inspector.
</p>

### Third-person aiming and shooting
Third-person aiming and shooting design that provides consistent aiming and shooting behaviour.

During the aim state, the character rotates towards the camera's forward direction while the weapon aligns with the same aiming direction. Inverse kinematics (IK) is applied to the character's hands to maintain a visually consistent weapon holding pose during aiming. The aiming system uses a camera-based raycast to determine the player's intended aim point and direction. The aim is calculated with the weapon muzzle angle to prevent illogical shooting behaviour caused by the difference between the camera position and weapon muzzle position. The weapon chooses the aim point as the shoot direction if the angle is within acceptable range, or the weapon muzzle forward as the shoot direction otherwise. The recoil is applied on the final shoot direction, and the direction is finally passed to the weapon system to perform the shooting behaviour.

Advantage:
- Provides balance between player aiming intention and weapon physical direction for shooting behaviour.
- Maintains visual consistency between player input, character rotation and weapon orientation.
- Provides flexible aiming and shooting foundation that can support different weapon configurations.

<p align="center">
  <br>
  <img src="Media/VersusMultiplayerShooter_ThirdPersonAimAndShoot_Diagram.png" width="720">
  <br>
  The diagram of the third-person aiming and shooting design.
  <br><br>
</p>

### Object pooling
A generic object pooling framework that centralizes the creation, retrieval and recycling of reusable gameplay objects.

A generic `ObjectPool<T>` was developed to manage reusable gameplay objects such as bullets. Individual pools are created through configurable `PoolDefinition` ScriptableObjects and initialized by a `PoolBootstrapper`, allowing different object types to be registered without modifying the pooling framework. `ObjectPoolManager` acts as a centralized manager for creating, retrieving and returning pooled objects. Individual pools implement the common `IObjectPool` interface, allowing the manager to store and interact with different generic `ObjectPool<T>` implementations through a unified abstraction. During object creation, each instance is automatically registered with its originating pool, allowing objects to be returned using only their instance reference without requiring external systems to track which pool they belong to. The framework also supports optional `IPoolable` lifecycle callbacks, enabling pooled objects to reset their internal state whenever they are retrieved from or returned to the pool.

Advantage:
- Provides a centralized system for managing different object pool types with Inspector-based configuration.
- Generic implementation supports reusability and scalability across different gameplay entity types.
- ScriptableObject-driven workflow automatically initializes and configures pools from ScriptableObject assets.
- Lifecycle callbacks automatically initialize and reset pooled objects when they are retrieved or returned.
- Automatic pool ownership tracking allows instances to be returned directly to their originating pool.

<p align="center">
  <br>
  <img src="Media/VersusMultiplayerShooter_ObjectPool_Architecture.png" width="960">
  <br>
  The architecture of the <code>ObjectPool</code>.
  <br><br>
  
  <img src="Media/VersusMultiplayerShooter_ObjectPool_RuntimeFlow.png" width="960">
  <br>
  The runtime flow of the <code>ObjectPool</code>.
  <br><br>

  <img src="Media/VersusMultiplayerShooter_PoolBootstrapper.png" width="480">
  <br>
  The example of the <code>PoolBootstrapper</code> in Unity Inspector.
</p>

## Technology
- **Unity** – Core game engine used for developing the game archtiecture and systems.
- **C#** – Primary programming language for gameplay mechanics and systems.
- **FishNet** - Networking solution of multiplayer session.
- **Microsoft Visual Studio** – IDE used for scripting and debugging.
- **GitHub + GitHub Desktop** - Version control and work merging for the project.

## Future Refinement
Although the prototype successfully established the foundation of a networked third-person shooter, several areas could be further improved to achieve a more complete gameplay experience and stronger technical architecture.

### Complete gameplay loop
The current prototype focuses on establishing the core multiplayer combat foundation, including player movement, weapon handling, aiming, shooting, damage and respawn systems. Future improvements would include **completing the full gameplay loop** with objective-based mechanics, round progression, economy systems, weapon purchasing and additional gameplay features to create a more complete multiplayer experience.

### Networking architecture and synchronization improvement
While the current implementation successfully establishes server-authoritative combat behaviour, some potential authoritative issues may remain. Further improvements could be made in **planning network ownership and synchronization responsibilities** earlier during development to ensure behaviours are handled properly especially for network layer. Future exploration would include advanced networking techniques such as **lag compensation, client-side prediction, server reconciliation and anti-cheating handling** to improve responsiveness and provide a smoother multiplayer experience.

### State architecture enhancement
The current state architecture provides a flexible foundation for managing gameplay states, but further improvements could increase its scalability. One potential enhancement is **introducing more configurable parameters** for `StateBehaviourSO`, allowing behaviours to be customized directly when assigned to states instead of requiring separate configurations. Additionally, the transition system, `TransitionSO` could be expanded to **support executing behaviours during state transitions** to handle transition-specific behaviours.

### Third-person aiming and shooting refinement
The current third-person aiming and shooting system provides a functional shooting experience by combining camera-based aiming, weapon direction calculation and recoil adjustment. However, further refinement is required to achieve a better balance between player responsiveness and realistic weapon behaviour. Future improvements could include **deeper research into aiming techniques, recoil handling and shooting feedback** commonly used in modern third-person shooters to design a better shooting experience.

### Input system centralization
The player input system has been set up, but the implementation was paused due to critical gameplay and networking issues that required prioritization. Future refinement would include **centralizing input handling into a dedicated input layer**, allowing gameplay systems to remain independent from direct input detection and improving scalability for different control schemes.

### Game visual polishing
The current prototype focuses mainly on functional gameplay systems, while visual and audio feedback remain minimized. Future improvements would include **adding and refining sound effects, user interfaces, visual effects, hit feedback and animations** to enhance the visual experience of the game.

<br>

This project provided valuable learning experiences through the challenges encountered during the development. The improvements identified throughout the process have strengthened my understanding of system design, networking and development planning, which I hope to apply in future projects, including my Final Year Project.

## Media
<p align="center">
  <img src="Media/VersusMultiplayerShooter_BasicGameplayDemoGif.gif" width="720">
  <br>
  The basic gameplay demo of the <em>Versus Multiplayer Shooter</em>.
  <br><br>

  <img src="Media/VersusMultiplayerShooter_NetworkingCombatDemoGif.gif" width="720">
  <br>
  The networking combat demo of the <em>Versus Multiplayer Shooter</em>.
  <br><br>
  
  <img src="Media/VersusMultiplayerShooter_WorldTeleportingDemoGif.gif" width="720">
  <br>
  The world teleporting demo of the <em>Versus Multiplayer Shooter</em>.
  <br><br>

  <img src="Media/VersusMultiplayerShooter_WeaponDataExample.png" width="480">
  <br>
  The example of <code>WeaponData</code> in Unity Inspector.
</p>
