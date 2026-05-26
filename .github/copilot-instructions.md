# GitHub Copilot Instructions for Colonist Bar KF (Continued) Mod Development

## Mod Overview

**Mod Name**: Colonist Bar KF (Continued)  
**Purpose**: This mod is an update of the original mod by Killface, with a focus on enhancing the utility and functionality of the colonist bar in RimWorld. It provides additional options for customization, sorting, and display.

## Key Features and Systems

- **Custom Sorting and Scaling**: The mod introduces the ability to sort colonists by various parameters, including a new "Melee" sorting option.
- **Enhanced Interactivity**: Right mouse clicks on any colonist icon open up a menu for additional options, while the middle mouse button activates the FollowMe™ feature.
- **Visual Enhancements**: Incorporates icon stats from 'Pawn State Icons™' and the FollowMe™ functionality, along with the ZoomToMouse™ feature for enhanced visual navigation.

## Coding Patterns and Conventions

- **Class Design**: The mod predominantly uses public classes for extending functionality, like `FloatMenuOptionNoClose`, `ColonistBarColonistDrawer_KF`, and `FollowMe`.
- **Method Implementation**: Private methods are often utilized for operations specific to particular classes, ensuring encapsulation and modular design.
- **Namespace Utilization**: Ensure the use of consistent namespace declarations to organize code logically.

## XML Integration

- The mod likely uses XML for defining game objects and settings, though specific XML files are not outlined in the summary. Ensure XML files are well-structured and adhere to RimWorld's schema.

## Harmony Patching

- **Purpose**: The mod uses Harmony for patching existing methods within RimWorld to add or alter functionality without modifying the game’s original code.
- **Implementation**: Use the `HarmonyPatches` class to organize and apply patches effectively. Ensure each patch is tested for compatibility and avoid conflicts with other mods.

## Suggestions for Copilot

- **File and Class Structure**: Ensure files correspond with distinct functional areas of the mod, using descriptive names (e.g., `ColBarHelper_KF.cs`, `ColonistBarDrawLocsFinder_KF.cs`).
- **Method Consistency**: Maintain convention in method naming, such as `TryGetEntryAt` and `ExposeData`, to keep code easily readable and maintainable.
- **Integration**: Suggest Copilot enhancements for expanding XML support and managing Harmony patches.
- **Error Handling**: Introduce Copilot suggestions for graceful error handling within the mod's functionality.
- **Localization**: Utilize Copilot to maintain and expand support for multiple languages outlined, such as Chinese, French, German, Russian, and Spanish.

### Notes

- **Localization Support**: Localize enum values, error messages, and gameplay texts to support multiple languages.
- **Testing**: Regularly test for compatibility with the latest RimWorld updates, using tools like RimSort for mod sorting.

Please ensure all contributions to the code maintain the stylistic and structural conventions established, focusing on clarity, efficiency, and maintainability.


This instruction file provides a detailed guide that should assist developers in maintaining and enhancing the Colonist Bar KF mod with clarity and consistency.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.
