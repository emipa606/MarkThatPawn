# Copilot Instructions for Mark That Pawn Mod

## Mod Overview and Purpose

**Mod Name**: Mark That Pawn

**Author**: Mlie

Mark That Pawn is a mod designed for RimWorld players who want a better way to manage and keep track of specific pawns during raids and other events. It allows players to mark any pawn with a selection of icons, making them easier to track, especially during chaotic combat situations. This prevents valuable targets from being lost in the action, ensuring you can identify and interact with them as needed.

## Key Features and Systems

1. **Customizable Icons**: Choose from various icon-sets and adjust the size and position of icons to suit your needs.
2. **Dynamic Icon Scaling**: Icons adjust relative to pawn size and viewing zoom-level.
3. **Icon Behavior Options**: Enable icons to pulse, rotate between applicable icons, display all icons upon hovering, or even appear over corpses.
4. **Automatic Marking Rules**: Define rules based on weapons, apparel, traits, skills, and other attributes to automatically mark pawns of interest.
5. **Priority Rules for Events**: Higher priority events such as being drafted or downed apply temporary rule sets.
6. **Gizmo Management**: Enable or disable gizmos based on pawn type.
7. **Integration with Other Mods**: Compatible with TD Find Lib and CAI 5000 fog of war features. BadgeDefs from Pawn Badge are also supported.
8. **Vehicle Support**: Compatible with Vehicle Framework, allowing for marking of non-human pawns.

## Coding Patterns and Conventions

- Use consistent naming conventions for clarity, particularly for types and members (e.g., `CAI5000FogCheck`).
- Organize C# files based on functionality, such as Harmony patches and dialog implementations.
- Follow RimWorld's standards for object-oriented design, focusing on modular and reusable components.

## XML Integration

- XML files are used for defining markers and updates. 
- Pay attention to the hierarchical structure and ensure correct linking between defs and the game engine.
- The `Markers.xml` file utilizes `MarkThatPawn.MarkerDef` to define icon sets.

## Harmony Patching

- Utilize Harmony to inject custom behaviors into existing game methods.
- Example Harmony patches:
  - `Pawn_GetGizmos`: Adds post-processing to the original pawn gizmos method.
  - `HediffSet_DirtyCache`: Refreshes caches post method execution.
  - `Pawn_HealthTracker_Downstates`: Adjust icon status based on health state changes.
- Make use of `TargetMethods` and `Postfix` for precise behavior modification without altering base game methods.

## Suggestions for Copilot

- **Autocompletion for XML Definitions**: Suggest new icons or marker sets within `Markers.xml` using previously defined examples as templates.
- **Harmony Patch Templates**: Provide templates and autocompletion for common Harmony patch patterns, such as adding post-processing to methods.
- **Code Commenting Assistance**: Encourage clear and descriptive commenting, especially around complex Harmony patches or rule logic.
- **Mod Compatibility Checks**: Assist in generating compatibility checks for integrated mods like TD Find Lib and vehicles.

For contributions, ideas, or feedback, feel free to leave a comment in our repository or join the community discussion on Discord!



### Instructions

- To suggest new icon sets or rules, refer to the format used in `Markers.xml`.
- When creating new C# classes, follow the established pattern and naming conventions for consistency.
- Test all Harmony patches thoroughly to ensure they behave as expected under various game scenarios.
- Regularly check mod dependencies and compatibility, particularly after game updates or mod changes by other authors.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).

