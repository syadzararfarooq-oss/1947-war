# Source validation

Run `python tools/validate_project.py` from the repository root.

The GitHub Actions workflow runs these dependency-free structural checks on relevant pushes, pull requests, and manual dispatches. A passing result confirms only that the expected Unity project files and basic source invariants are present.

It does **not** compile C# with Unity, create an APK, or validate performance and touch controls on a device. Those checks remain part of the licensed Unity Android build and Redmi A5 QA process.
