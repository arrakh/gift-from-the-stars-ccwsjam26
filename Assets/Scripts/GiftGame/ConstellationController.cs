using System;
using System.Collections.Generic;
using PDollarGestureRecognizer;
using UnityEngine;

namespace GiftGame
{
    public class ConstellationController : MonoBehaviour
    {
        [SerializeField] private Dictionary<string, ConstellationData> constellations = new ();
        [SerializeField] private DrawingController drawingController;
        [SerializeField] private FlashUI flashUi;
        [SerializeField] private Transform elementParent;

        private List<ElementObject> spawnedElements = new();

        private void OnEnable() => drawingController.OnShapeDrawn += OnShapeDrawn;
        private void OnDisable() => drawingController.OnShapeDrawn -= OnShapeDrawn;

        private void OnShapeDrawn(Result result)
        {
            if (!constellations.TryGetValue(result.GestureClass.ToLowerInvariant(), out var constellation)) return;
            
            flashUi.StartFlash(0.1f, 0.6f);
            drawingController.ClearDrawing();
            
            var element = Instantiate(constellation.elementPrefab, elementParent);
            spawnedElements.Add(element);
        }
    }
}