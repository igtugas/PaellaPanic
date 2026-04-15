using UnityEngine;

namespace PaellaPanic.Gameplay
{
    // Unity setup:
    // 1) Add this to each ingredient UI button.
    // 2) Set Ingredient Id in Inspector (examples: "rice", "shrimp", "saffron").
    // 3) Hook Button OnClick -> IngredientButton.OnButtonPressed().
    public class IngredientButton : MonoBehaviour
    {
        [SerializeField] private string ingredientId;
        [SerializeField] private GameplayController gameplayController;

        public string IngredientId => ingredientId;

        private void Awake()
        {
            if (gameplayController == null)
            {
                gameplayController = GameplayController.Instance;
            }
        }

        public void OnButtonPressed()
        {
            if (gameplayController == null)
            {
                gameplayController = GameplayController.Instance;
            }

            if (gameplayController == null)
            {
                Debug.LogWarning("[Paella Panic] IngredientButton has no GameplayController assigned.");
                return;
            }

            bool isCorrect = gameplayController.SubmitIngredient(ingredientId);
            if (isCorrect)
            {
                Debug.Log($"[Paella Panic] Ingredient button correct: {ingredientId}");
            }
            else
            {
                Debug.LogWarning($"[Paella Panic] Ingredient button incorrect: {ingredientId}");
            }
        }
    }
}
