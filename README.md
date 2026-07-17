# Versus Multiplayer Shooter
<p align="center">
  A multiplayer third-person shooter prototype built with Unity and FishNet.
  <br><br>
  <img src="Media/VersusMultiplayerShooter_Page.png" width="480">
</p>

## Overview
This project is a multiplayer third-person shooter prototype developed with a team of 2 members during the Industrial Training course. The project aims to explore the design and implementation of a competitive team-based action game in networking environment.

Inspired by tactical shooters, the project combines objective-based gameplay with a unique world-switching mechanic. The game concept features two opposing teams with distinct objectives: one team attacks and plants an objective while the other defends and attempts to stop or reverse the objective. Players are intended to earn in-game currency to purchase weapons and abilities between rounds. To distingush from other tactical shooters, the project introduces the concept of switching between two nearly identical worlds, creating additional strategic possibilities during the gameplay.

Due to the internship timeframe, development focused on establishing the project's technical foundation rather than completing and enriching the full gameplay loop. The implemented prototype includes multiplayer networking, player synchronization, weapon handling, combat mechanics, health management, respawning and world switching. These systems provide the core framework required for expanding the project into a complete multiplayer experience.

## Role
During the internship, development responsibilities evolved throughout the project based on implementation priorities rather than fixed roles. However, working as **game programmer** during the course, both of us collaborated across these gameplay systems to complete the prototype as the development progressed. My primary contributions included:

- **Weapon behaviour system** - Developed the core weapon behaviours from a base weapon system draft.
- **Aiming visualization** - Implemented and configured character aiming and third-person cinemachine camera.
- **Stat and state system integration** - Integrated and refined reusable stat and state framework.
- **Combat state system** - Designed the combat state machine for aiming and reloading behaviours.
- **Server-authorative combat behaviour** - Collaborated to authorize the combat behaviours over server.
- **Visual synchronization** - Synchronized and refined the shooting visual and character aiming.
- **Object pooling system** - Implementated custom object pooling system for object reusability such as bullet.

My teammate primary handled the multiplyer networking (includes server setup, client connections and synchronziation), player equipment design, player teleporting and basic UI for gameplay.

## Gameplay Feature

## Technical Feature

## Technology
- **Unity** – Core game engine used for developing the game archtiecture and systems.
- **C#** – Primary programming language for gameplay mechanics and systems.
- **FishNet** - Networking solution of multiplayer session.
- **Microsoft Visual Studio** – IDE used for scripting and debugging.
- **GitHub + GitHub Desktop** - Version control and work merging for the project.

## Media

