# Color Block Crush Prototype

## Architecture

The project is split into three main layers:

- **Definitions / ScriptableObjects**: authoring data for levels, colors, block columns, shooter queues, and charge counts.
- **Runtime state and services**: pure gameplay state such as board state, shooter queues, active slots, combat resolution, deployment, and outcome evaluation.
- **Presentation / MonoBehaviours**: Unity views for board blocks, shooters, slots, projectiles, feedback, UI screens, sounds, and haptics.

Gameplay is coordinated by the bootstrap and gameplay controller. The bootstrap chooses and loads levels, builds runtime state, creates views, and handles win/loss UI flow. The gameplay controller runs combat timing, deployment animations, projectile flight, feedback, and final outcome checks.

## Creating And Modifying Levels

Use the custom editor:

`Tools > Color Block Crush > Level Editor`

From there you can:

- Create or duplicate `LevelDefinition` assets.
- Configure block columns and block positions.
- Configure shooter queue columns, shooter colors, and charge counts.
- Validate whether shooter charges can clear the configured blocks.
- Randomize levels from the `Randomize` tab.

The randomizer uses the current number of block columns and shooter columns. You configure how many blocks of each color should exist, the maximum layers per block position, and the shooter charge range. Multi-layer block positions are generated with a single color only, so different colors are never stacked in one position.

## Improvements for production version

• Replace current instantiate and destroy setup with pooling system

• Improve level editor system, with seperate scene and more convenient way to edit blocks.

• Improve visuals with more particle systems, and shaders.

• Improve blocks and board system to be more flexible, to be able to add some custom blocks, like blocks that can take 2x2 grid


## Used Tools

Kenney assets, Jetbrains Rider, Codex as AI Assistant. 

Android video demo:
https://drive.google.com/file/d/1WzScV-2LJvK31vY7A38w9GrSt2uvG3jS/view?usp=drive_link



