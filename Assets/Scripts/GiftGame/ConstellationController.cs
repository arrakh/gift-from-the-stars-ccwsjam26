using System;
using System.Collections.Generic;
using System.Linq;
using PDollarGestureRecognizer;
using UnityEngine;

namespace GiftGame
{
    public class ConstellationController : MonoBehaviour
    {
        [SerializeField] private Transform giftSpawnPoint;
        [SerializeField] private Dictionary<string, ConstellationData> constellations = new ();
        [SerializeField] private List<ConstellationRecipeData> recipes = new ();
        [SerializeField] private DrawingController drawingController;
        [SerializeField] private FlashUI flashUi;
        [SerializeField] private Transform elementParent;

        private List<ElementObject> spawnedElements = new();
        private List<string> currentIngredients = new();

        private Dictionary<string, ConstellationRecipeData> recipesDict = new();

        private void OnEnable() => drawingController.OnShapeDrawn += OnShapeDrawn;
        private void OnDisable() => drawingController.OnShapeDrawn -= OnShapeDrawn;

        private void Awake()
        {
            BuildRecipeDictionary();
        }

        private void BuildRecipeDictionary()
        {
            foreach (var r in recipes)
            {
                var key = GetRecipeKey(r.recipe);
                recipesDict[key] = r;
                Debug.Log($"Registered recipe {r.giftPrefab.name} with key {key}");
            }
        }

        private string GetRecipeKey(IEnumerable<string> ingredients)
            => string.Join('-', ingredients.Select(x => x.ToLowerInvariant()));

        private void OnShapeDrawn(Result result)
        {
            if (!constellations.TryGetValue(result.GestureClass.ToLowerInvariant(), out var constellation)) return;
            
            flashUi.StartFlash(0.05f, 0.6f);
            drawingController.ClearDrawing();
            
            var element = Instantiate(constellation.elementPrefab, elementParent);
            spawnedElements.Add(element);
            currentIngredients.Add(element.IngredientId);

            var key = GetRecipeKey(currentIngredients);
            Debug.Log(key);

            if (!recipesDict.TryGetValue(key, out var recipe)) return;
            
            //GOT RECIPE
            
            flashUi.StartFlash(0.15f, 2f);

            CleanElements();
            
            Instantiate(recipe.giftPrefab, giftSpawnPoint.position, Quaternion.identity);
        }

        private void CleanElements()
        {
            foreach (var element in spawnedElements)
                Destroy(element);
            spawnedElements.Clear();
            currentIngredients.Clear();
        }
    }
}