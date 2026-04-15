# Paella Panic (Unity 2D Mobile)

Scalable Unity 2D mobile scaffold for Android and iOS with modular game flow and a data-driven recipe gameplay loop.

## Folder Structure

```text
Assets/
|- Art/
|- Prefabs/
|- Scenes/
|- Scripts/
|  |- Core/
|  |  |- GameManager.cs
|  |  |- GameState.cs
|  |  |- SceneIds.cs
|  |  |- SceneLoader.cs
|  |- Gameplay/
|  |  |- GameplayController.cs
|  |  |- IngredientButton.cs
|  |  |- RecipeActionType.cs
|  |  |- RecipeData.cs
|  |  |- RecipeStep.cs
|  |- UI/
|     |- UIManager.cs
|- UI/
```

## Scene Names (exact)

1. `MainMenu`
2. `Gameplay`
3. `Result`

Add these scenes in the same order to `File > Build Settings`.

## Core Setup in Unity

### 1) Bootstrap systems

1. In `MainMenu`, create an empty GameObject named `Systems`.
2. Add `GameManager`.
3. Add `SceneLoader`.
4. Assign `SceneLoader` into `GameManager -> Scene Loader`.
5. Make `Systems` a prefab and place it in each scene.

### 2) Gameplay scene objects

1. In `Gameplay`, create `GameplayController` GameObject.
2. Add `GameplayController` component.
3. Optional but recommended: create a `RecipeData` asset from `Create -> Paella Panic -> Gameplay -> Recipe Data`.
4. Add steps in Inspector (Ingredient / Timing / Heat).
5. Assign the `RecipeData` asset to `GameplayController -> Recipe Data`.

If no recipe asset is assigned, a fallback test recipe is used.

## Gameplay Loop (implemented)

1. Load recipe (`GameplayController.LoadRecipe`).
2. Show current step via `OnStepChanged`.
3. Wait for input (`SubmitIngredient`, `SubmitTiming`, `SubmitHeat`).
4. Validate against step expected value.
5. On success: log success, add score, and move to next step.
6. On error: log error, apply penalty, and stay on current step.
7. When all steps complete, finish recipe and move to `Result`.

## How To Test Gameplay in Unity

1. Open `MainMenu` scene and press Play.
2. Click Play button to load `Gameplay`.
3. In `Gameplay` UI, press ingredient buttons.
4. Enter timing value in input field and submit.
5. Set heat slider and submit.
6. Watch Console logs: `SUCCESS` means correct input, `ERROR` means wrong input or wrong action type.
7. Complete all steps to auto-transition to `Result`.

## How To Assign Ingredients to Buttons

1. Create a UI Button (example: `RiceButton`).
2. Add `IngredientButton` component.
3. Set `Ingredient Id` in Inspector (example: `rice`).
4. In Button `OnClick`, add that same button object.
5. Select method: `IngredientButton -> OnButtonPressed()`.
6. Repeat for each ingredient (`shrimp`, `saffron`, etc.).

Ingredient correctness is matched against the current recipe step expected ingredient value.

## UI Wiring (Inspector)

In `UIManager` (Gameplay scene), optionally assign:

1. `Current Step Text` to display current recipe instruction.
2. `Feedback Text` for success/error messages.
3. `Timing Input Field` and hook submit button -> `OnSubmitTimingPressed()`.
4. `Heat Slider` and hook submit button -> `OnSubmitHeatPressed()`.

## Architecture Notes

1. `GameManager` handles global states and scene flow.
2. `GameplayController` owns recipe progression and validation.
3. `UIManager` only displays state and forwards UI input.
4. `RecipeData` + `RecipeStep` make new recipes easy to add without code changes.
