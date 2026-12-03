using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GiftGame
{
    public class TempButtonsUI : MonoBehaviour
    {
        [SerializeField] private DrawingController drawing;
        [SerializeField] private GameObject[] allButtons;

        public void SetEnableAll(bool enable)
        {
            foreach (var btn in allButtons)
                btn.SetActive(enable);
        }

        private void Update()
        {
            if (Keyboard.current.tabKey.wasPressedThisFrame) drawing.SetIsDrawing(!drawing.IsDrawing);
        }
    }
}