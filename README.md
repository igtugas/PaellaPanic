# Paella Panic (Unity 2D Mobile)

Unity 2D mobile scaffold with modular gameplay subsystems for recipe flow, score, timing, and heat control.

## Scripts Overview

- `Core/`
  - `GameManager`: global state + scene flow
  - `SceneLoader`: async scene loading
- `Gameplay/`
  - `GameplayController`: orchestrates recipe loop and validates input types per current step
  - `RecipeData`, `RecipeStep`, `RecipeActionType`: data-driven recipe model
  - `ScoreManager`: match score lifecycle and bonuses/penalties
  - `HeatController`: moving heat value + structured heat result
  - `TimingController`: moving timing marker + structured timing result
  - `IngredientButton`: ingredient input forwarder
- `UI/`
  - `UIManager`: presentation + user input forwarding only

## Inspector Wiring

### Systems object (persistent)

On `Systems` GameObject (prefab used in all scenes):

1. Add `GameManager`
2. Add `SceneLoader`
3. Add `ScoreManager` (recommended, but GameplayController can auto-create if missing)
4. Assign `SceneLoader` to `GameManager`

### Gameplay scene

On `GameplayController` GameObject:

1. Add `GameplayController`
2. Add `HeatController`
3. Add `TimingController`
4. Assign in `GameplayController`:
   - `Recipe Data`
   - `Score Manager` (optional if singleton exists)
   - `Heat Controller`
   - `Timing Controller`

### Ingredient buttons

For each ingredient button:

1. Add `IngredientButton`
2. Set `Ingredient Id` (example: `rice`, `shrimp`, `saffron`)
3. In Button `OnClick`, call `IngredientButton.OnButtonPressed()`

### UIManager (per scene UI root)

Assign optional references:

1. `scoreText`
2. `resultScoreText`
3. `currentStepText`
4. `feedbackText`
5. `heatUiRoot` + `heatValueSlider` + optional `heatValueText`
6. `timingUiRoot` + `timingValueSlider` + optional `timingValueText`
7. `gameplayController` (or leave empty to auto-find singleton)

Hook submit buttons:

- Timing submit button -> `UIManager.OnSubmitTimingPressed()`
- Heat submit button -> `UIManager.OnSubmitHeatPressed()`

## Gameplay Validation Rules

- Only the current step input type is accepted.
- Wrong input type is rejected and treated as critical error penalty.
- Ingredient step:
  - correct -> bonus + advance
  - wrong -> penalty + stay on step
- Timing step:
  - perfect/good -> advance (perfect gives bonus)
  - bad -> penalty + stay on step
- Heat step:
  - perfect/good -> advance (perfect gives bonus)
  - bad -> penalty + stay on step
- Final score is preserved through Result scene via `ScoreManager` and also passed to `GameManager.EndGame`.

## Quick Testing Checklist

1. Open `MainMenu`, press Play, tap Play button.
2. In Gameplay:
   - Ingredient step: tap wrong ingredient first, then correct one.
   - Timing step: submit at different marker positions to see bad/good/perfect.
   - Heat step: submit at different heat values to see bad/good/perfect.
3. Watch Console logs and UI feedback text.
4. Confirm score changes after each submission.
5. Complete recipe and verify final score appears in `Result` scene.
