# GitHub Copilot Instructions for RimWorld Mod: Colonist Bar KF (Continued)

## Mod Overview and Purpose
Colonist Bar KF (Continued) is an update to the Killfaces mod for RimWorld. It provides additional customization options for the colonist bar, including the ability to sort by melee and other features. The mod has been developed to enhance user experience by allowing more control over the display of colonists and their information.

## Key Features and Systems
- **Custom Sorting**: Users can sort colonists by various attributes, including melee.
- **Custom Scaling**: Allows users to adjust the size of the colonist bar icons.
- **FollowMe™ Functionality**: Enabling users to follow a selected colonist by clicking the middle mouse button.
- **Icon Stats**: Based on the Pawn State Icons™ by Dan Sadler, providing detailed information about each colonist.
- **ZoomToMouse™ Functionality**: Allows users to zoom into the colonist bar by clicking the right mouse button.

## Coding Patterns and Conventions
- **Namespaces**: Use clear and descriptive namespaces to organize code. For example, `KillfaceTools.FMO` for floating menu-related classes.
- **Class Names**: Use PascalCase for class names. For example, `FloatMenuLabels`, `FloatMenuNested`.
- **Method Names**: Use PascalCase for method names. For example, `DoWindowContents`, `FloatMenuNested`, `PostClose`.
- **Constants and Static Fields**: Use uppercase letters for constants and static fields. For example, `MAX_ICON_SIZE`.
- **Comments**: Write clear and concise comments to explain complex logic or important sections of code.

## XML Integration
The mod uses XML for configuration and translation. Key XML files and their purposes include:

- **KeyBindingDef/keybinding.xml**: Contains key bindings for the mod's features.

## Harmony Patching
The mod uses Harmony for patching vanilla RimWorld code. Key patched methods and their purposes include:

- **ColonistBar_KF.ColonistBarOnGUI_Prefix**: Patches the method to add custom sorting and scaling features to the colonist bar.

## Suggestions for Copilot
- **Custom Sorting Implementation**: Provide examples of how to implement custom sorting algorithms for colonists.
- **Harmony Patching**: Offer guidance on how to create and apply Harmony patches to modify vanilla RimWorld behavior.
- **XML Configuration**: Give examples of how to structure and modify XML configuration files for the mod.

## Contributing Guidelines
If you contribute to the mod, please follow these guidelines:

- **Fork the Repository**: Fork the repository to your own GitHub account.
- **Create a Branch**: Create a new branch for your changes.
- **Make Changes**: Implement your changes following the coding patterns and conventions.
- **Test Your Changes**: Ensure that your changes work as expected and do not break existing functionality.
- **Submit a Pull Request**: Submit a pull request with a clear description of your changes.

## Support and Reporting Issues
- **Discord Channel**: Use the Discord channel for error reporting and support.
- **Log Uploader**: Always provide logs using the Log Uploader when reporting issues.
- **Mod Sorting**: Use RimSort to sort your mods to avoid conflicts.

## License
All textures ©Killface. Please do not repost without asking.


This `.github/copilot-instructions.md` file provides detailed guidelines and instructions for contributors and users of the Colonist Bar KF (Continued) mod, helping them to understand the mod's features, coding conventions, and how to use GitHub Copilot effectively.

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
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

