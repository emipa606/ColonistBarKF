# GitHub Copilot Instructions for Colonist Bar KF (Continued)

## Mod Overview and Purpose

The "Colonist Bar KF (Continued)" mod is an updated version of Killface's original Colonist Bar mod for the game RimWorld 1.0. It provides additional customization options for the vanilla colonist bar, offering improved sorting, scaling, and interaction capabilities. Despite development being ceased, this mod remains a functional and valuable enhancement for players seeking more control and information at a quick glance.

## Key Features and Systems

- **Custom Sorting and Scaling**: Provides players with the flexibility to sort colonists based on various attributes, such as melee skill. Custom scaling allows the player to adjust the bar for optimal visibility.
- **Enhanced Interaction Options**: New options are available via a Right Mouse Button click on any colonist icon, streamlining user interactions.
- **FollowMe™ Functionality**: Updated by alexschrod, this feature, originally by Fluffy, allows users to follow colonists more intuitively using the Middle Mouse Button.
- **Mood Bar Explanation**: Detailed mood bar gradients provide insight into colonist mood stages from minor to major break risks.
- **Localized Support**: The mod is translated into multiple languages including Chinese, French, German, Russian, and Spanish.

## Coding Patterns and Conventions

- **Naming Conventions**: Follow consistent naming patterns for classes, methods, and members to maintain readability and adherence to C# conventions (e.g., `PascalCase` for classes and methods, `camelCase` for local variables).
- **Structuring**: Keep related methods and properties organized within their class for clarity. For instance, methods related to colonist bar drawing should remain within the `ColonistBarDrawLocsFinder_KF` class.
- **Avoiding Code Duplication**: Reuse code efficiently by creating utility methods where applicable.

## XML Integration

- **XML Configuration**: Use XML files to define configuration options, such as key bindings. Although there is only one XML (`keybinding.xml`) present, it is crucial to correctly map game keys to ensure smooth interaction.
- **Localization**: Maintain XML files for translation support, enhancing accessibility for non-English speakers.

## Harmony Patching

- **Harmony Dependency**: The project uses `brrainz.harmony` for modifying existing game methods without directly altering base game files.
- **Custom Patches**: Ensure patches target specific methods safely, using attributes such as `[HarmonyPatch]` and incorporating error checking to prevent unintended side effects.

## Suggestions for Copilot

1. **Auto-complete Code**: Assist with writing common modding patterns, suggesting improvements to existing sorting algorithms or scaling logic.
2. **Error Handling**: Offer snippets for robust error checking, particularly useful for Harmony patches.
3. **Code Refactoring**: Recommend refactoring techniques to improve code efficiency and maintainability, especially in classes with complex logic such as `CompPSI`.
4. **Documentation**: Generate comments and documentation templates to ensure that all classes and methods are well-documented.
5. **Localization Support**: Automatically generate placeholders for new translations when adding new features or options.

By adhering to these guidelines, the mod's development process can be enhanced, ensuring maintainability and a seamless player experience.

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
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

