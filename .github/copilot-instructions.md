## .github/copilot-instructions.md

# Mark That Pawn Modding Guide

## Mod Overview and Purpose

**Mark That Pawn** is a RimWorld mod that allows players to mark pawns with icons for easier tracking. The mod provides several customization options, including changing the size and position of icons, selecting different icon sets, and applying rules based on various pawn attributes. The goal is to enhance the gameplay experience by making it easier to manage and identify specific pawns during raids or other events.

## Key Features and Systems

### Core Features
- **Icon Marking**: Assign icons to pawns to track them better.
- **Customization**: Change icon size, position, and set.
- **Relative Icon Size**: Adjust icon size based on pawn size.
- **Zoom-based Icon Size**: Increase icon size when zoomed out.
- **Pawn Type-Based Icon Sets**: Different icon sets for different pawn types.
- **Gizmo Disabling**: Disable gizmos based on pawn type.
- **Pulsing Icons**: Icons pulse like the question mark over traders.
- **Hover and Select Display**: Show all applicable icons when hovering or selecting pawns.
- **Corpse Marking**: Show icons on corpses.

### Advanced Features
- **Auto-Marking Rules**: Define rules to automatically mark pawns based on various attributes (e.g., weapons, apparels, skills, traits). Faction and ideology icon rules use the game's resolved icon textures, including its fallback textures.
- **Priority Rules**: Apply rules based on events like drafting, downing, or mental states.
- **TD Find Lib Integration**: Use search filters from TD Find Lib for more complex rules.
- **Fog of War Support**: Compatibility with the CAI 5000 Fog of War mod.
- **BadgeDefs Import**: Import marker sets from Pawn Badge mod.

## Coding Patterns and Conventions

### C# Coding Style
- **Naming Conventions**: Use PascalCase for class names and camelCase for method and variable names.
- **Comments**: Write clear and concise comments for complex logic and important code sections.
- **Error Handling**: Implement appropriate error handling and logging.
- **Modding Conventions**: Follow RimWorld modding conventions, such as using Harmony for patching and adhering to the modding API.

### XML Coding Style
- **Structure**: Use clear and organized XML structures.
- **Attributes and Elements**: Use attributes for simple properties and elements for complex data.
- **Def Files**: Adhere to RimWorld def file conventions and structure.

## XML Integration

### Def Files
- **Markers.xml**: Contains definitions for different marker sets.
- **UpdateInfo.xml**: Contains update information for the mod.
- **TranslationTemplate**: Contains templates for translation files.

### Adding New Icon Sets
To add a new icon set, create a new XML file with the following structure:
xml
<Defs>
    <MarkerDef>
        <defName>MyNewIconSet</defName>
        <label>My New Icon Set</label>
        <description>A custom icon set.</description>
        <icons>
            <IconDef>
                <defName>Icon1</defName>
                <iconPath>Path/To/Icon1.png</iconPath>
            </IconDef>
            <IconDef>
                <defName>Icon2</defName>
                <iconPath>Path/To/Icon2.png</iconPath>
            </IconDef>
        </icons>
    </MarkerDef>
</Defs>


## Harmony Patching

### Core Patches
- **Corpse_TickRare.cs**: Postfix patch to update corpse icon states.
- **Pawn_GetGizmos.cs**: Postfix patch to modify pawn gizmos.
- **HediffSet_DirtyCache.cs**: Postfix patch to update hediff sets.
- **Pawn_HealthTracker_Downstates.cs**: Postfix patch to handle downstates.

### Creating Patches
To create a new patch, follow these steps:
1. **Create a new Harmony class**:
    csharp
    using HarmonyLib;
    using RimWorld;
    using Verse;

    namespace MarkThatPawn.Harmony
    {
        [HarmonyPatch(typeof(Corpse), nameof(Corpse.TickRare))]
        public static class Corpse_TickRare
        {
            public static void Postfix(Corpse __instance)
            {
                // Custom logic
            }
        }
    }
    
2. **Register the patch**:
    csharp
    Harmony harmony = new Harmony("Mlie.MarkThatPawn");
    harmony.PatchAll();
    

## Suggestions for Copilot

### C# Suggestions
- Use Copilot to generate methods and classes based on existing patterns.
- Utilize Copilot for error handling and logging templates.
- Use Copilot to generate Harmony patches based on existing examples.

### XML Suggestions
- Use Copilot to generate XML structures for new def files.
- Use Copilot to validate and update existing XML files.

By following these guidelines, you can effectively utilize Copilot to enhance your development process and contribute to the **Mark That Pawn** mod. If you have any specific questions or need further assistance, feel free to ask!

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

