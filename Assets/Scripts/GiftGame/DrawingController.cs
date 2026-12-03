using System;
using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using PDollarGestureRecognizer;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GiftGame
{
    public class DrawingController : MonoBehaviour
    {
        private const string SHAPE_SET_PATH = "ShapeSets";
        
        [Header("References")]
        [SerializeField] private Transform gestureOnScreenPrefab;
        [SerializeField] private SpriteRenderer drawingOverlay;
        [SerializeField] private TempButtonsUI tempButtons;
        [SerializeField] private Button clearButton;
        [SerializeField] private GraphicRaycaster[] blockDrawingRaycasters;

        [Header("Design")] 
        [SerializeField] [Range(0f, 1f)] private float minimumDrawScore = 0.7f;
        
        [Header("Anim")] 
        [SerializeField] private AnimationCurve fadeCurve;
        [SerializeField] private float fadeDuration = 0.4f;
        
        [Header("Debug")] 
        [SerializeField] private GameObject debugGroup;
        [SerializeField] private TMP_Text debugText;
        [SerializeField] private TMP_InputField shapeNameInput;
        [SerializeField] private Button addShapeButton;
        [SerializeField] private Toggle isDebugToggle;
        
        public bool IsDrawing => isDrawing;
        public event Action<Result> OnShapeDrawn; 
        
        private List<Gesture> trainingSet = new List<Gesture>();

        private List<Point> points = new List<Point>();
        private int strokeId = -1;
        private Tween fadeTween;
        private bool isDrawing;
		private int vertexCount = 0;
		private bool recognized;

        private List<LineRenderer> gestureLinesRenderer = new List<LineRenderer>();
        private LineRenderer currentGestureLineRenderer;
        private Pointer pointer;
        private Vector3 virtualKeyPosition;
        
        private readonly List<RaycastResult> uiHits = new List<RaycastResult>();
        
        private void Awake()
        {
            Initialize();
        }

        public void Initialize()
        {
            pointer = Pointer.current;
            
            TextAsset[] gesturesXml = Resources.LoadAll<TextAsset>(SHAPE_SET_PATH + "/");
            foreach (TextAsset gestureXml in gesturesXml)
                trainingSet.Add(GestureIO.ReadGestureFromXML(gestureXml.text));
            
            clearButton.onClick.AddListener(ClearDrawing);
            
        #if UNITY_EDITOR
            addShapeButton.onClick.AddListener(OnAddShape);
        #endif
            
        }

        public void ClearDrawing()
        {
            points.Clear();

            foreach (LineRenderer lineRenderer in gestureLinesRenderer)
            {
                lineRenderer.positionCount = 0;
                Destroy(lineRenderer.gameObject);
            }

            gestureLinesRenderer.Clear();
        }

#if UNITY_EDITOR
        private void OnAddShape()
        {
            var shapeName = shapeNameInput.text;

            if (string.IsNullOrEmpty(shapeName))
            {
                debugText.text = "Shape name is empty!";
                return;
            }
            
            var path = Path.Combine(Application.dataPath, "Resources", SHAPE_SET_PATH, $"{shapeName}-{DateTime.Now.ToFileTime()}.xml");
            GestureIO.WriteGesture(points.ToArray(), shapeName, path);
            trainingSet.Add(new Gesture(points.ToArray(), shapeName));
            
            shapeNameInput.text = "";

            debugText.text = $"Shape saved to {path}";
        }
        #endif

        private void Update()
        {
            clearButton.gameObject.SetActive(isDrawing);
            DebugUpdate();
            
            if (!isDrawing) return;
            if (EventSystem.current.IsPointerOverGameObject()) return;
            
            ReadPositionUpdate();
            InitStroke();
            DrawUpdate();
            
            if (pointer.press.wasReleasedThisFrame) TryRecognize();

        }

        private void DebugUpdate()
        {
            isDebugToggle.gameObject.SetActive(isDrawing);
            debugGroup.SetActive(isDebugToggle.isOn && isDrawing);
        }

        private void DrawUpdate()
        {
            if (!pointer.press.isPressed) return;
            points.Add(new Point(virtualKeyPosition.x, -virtualKeyPosition.y, strokeId));

            currentGestureLineRenderer.positionCount = ++vertexCount;
            currentGestureLineRenderer.SetPosition(vertexCount - 1, Camera.main.ScreenToWorldPoint(new Vector3(virtualKeyPosition.x, virtualKeyPosition.y, 10)));
        }

        private void InitStroke()
        {
            if (!pointer.press.wasPressedThisFrame) return;
            
            if (recognized)
            {
                recognized = false;
                strokeId = -1;

                ClearDrawing();
            }

            ++strokeId;

            Transform tmpGesture = Instantiate(gestureOnScreenPrefab, transform.position, transform.rotation) as Transform;
            currentGestureLineRenderer = tmpGesture.GetComponent<LineRenderer>();

            gestureLinesRenderer.Add(currentGestureLineRenderer);

            vertexCount = 0;
        }

        private void ReadPositionUpdate()
        {
            if (!pointer.press.isPressed) return;
            var mouse = pointer.position.ReadValue();
            virtualKeyPosition = new Vector3(mouse.x, mouse.y);
        }

        public void TryRecognize()
        {
            Gesture candidate = new Gesture(points.ToArray());
            Result result = PointCloudRecognizer.Classify(candidate, trainingSet.ToArray());
            if (result.Score < minimumDrawScore)
            {
                debugText.text = "";
                return;
            }

            debugText.text = result.GestureClass + " - " + result.Score;
            OnShapeDrawn?.Invoke(result);
        }

        public void SetIsDrawing(bool drawing)
        {
            isDrawing = drawing;
            
            var targetAlpha = isDrawing ? 1 : 0;
            fadeTween?.Kill();
            drawingOverlay.DOFade(targetAlpha, fadeDuration).SetEase(fadeCurve);
            
            tempButtons.SetEnableAll(!drawing);
        }
    }
}
