# GitHub Copilot Instructions for Colonist Bar KF (Continued)

## Mod Overview and Purpose
Colonist Bar KF (Continued) is an update to the Killfaces mod for RimWorld. The mod provides additional options and functionality for the Colonist Bar, allowing for custom sorting and scaling. It includes features such as 'FollowMe™' functionality via Middle Mouse Button click, and icon stats based on 'Pawn State Icons™' by Dan Sadler. The mod is available in multiple languages, including Chinese, English, French, German, Russian, and Spanish.

## Key Features and Systems
- **Custom Sorting and Scaling:** Users can customize the sorting and scaling of colonist icons.
- **Right Mouse Button Menu:** Access to new options and sorting through Right Mouse Button click on any colonist icon.
- **FollowMe™ Functionality:** Middle Mouse Button click to follow a colonist.
- **Icon Stats:** Includes stats based on 'Pawn State Icons™' by Dan Sadler.
- **Multiple Languages:** Supports Chinese, English, French, German, Russian, and Spanish.

## Coding Patterns and Conventions
- **C# Files:** The mod is primarily written in C# and includes the following key files:
  - `FloatMenuLabels.cs`: Contains the `FloatMenuLabels` class.
  - `Textures.cs`: Contains the `Textures` class.
  - `CompPSI.cs`: Contains the `CompPSI` class, including various member functions.
  - `FloatMenuOptionNoClose.cs`: Contains the `FloatMenuOptionNoClose` class.
  - `Tools.cs`: Contains the `Tools` class, including various member functions.
  
- **XML Files:** The mod includes XML configuration files for defining key bindings, located in the `TranslationTemplate` directory.

## XML Integration
The mod uses XML configuration files to define key bindings for the colonist bar options. The key bindings are defined in the `keybinding.xml` file located in the `TranslationTemplate\KeyBindingDef` directory.

## Harmony Patching
The mod uses the Harmony patching framework to integrate with the core RimWorld game mechanics. The Harmony dependency is specified in the mod's metadata, and Harmony patches are used to modify and extend the game's functionality.

## Suggestions for Copilot
1. **Code Snippets for Custom Sorting and Scaling:**
   - Provide code snippets for custom sorting and scaling logic, focusing on the `CompPSI` class.
   
2. **Harmony Patch Examples:**
   - Provide examples of Harmony patches used in the mod to extend game functionality.
   
3. **XML Configuration Templates:**
   - Provide templates for XML configuration files used for defining key bindings.
   
4. **FollowMe™ Functionality:**
   - Provide code snippets for implementing 'FollowMe™' functionality, focusing on the `CompPSI` class and event handling.
   
5. **Localization Support:**
   - Provide examples of how to add support for additional languages, including XML structure and translation strings.
   
6. **Error Reporting and Logging:**
   - Provide guidance on error reporting and logging, including best practices and tools for debugging.

By following these guidelines, developers can contribute to the Colonist Bar KF (Continued) mod and enhance its functionality, while ensuring consistency with the existing codebase and conventions.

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

