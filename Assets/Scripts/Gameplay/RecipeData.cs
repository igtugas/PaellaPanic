using System.Collections.Generic;
using UnityEngine;

namespace PaellaPanic.Gameplay
{
    [CreateAssetMenu(
        fileName = "RecipeData",
        menuName = "Paella Panic/Gameplay/Recipe Data",
        order = 1)]
    public class RecipeData : ScriptableObject
    {
        [SerializeField] private string recipeName = "Classic Paella";
        [SerializeField] private List<RecipeStep> steps = new List<RecipeStep>();

        public string RecipeName => recipeName;
        public IReadOnlyList<RecipeStep> Steps => steps;

        public bool HasSteps()
        {
            return steps != null && steps.Count > 0;
        }
    }
}
