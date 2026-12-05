using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GiftGame
{
    public class GrabController : MonoBehaviour
    {
        private Camera camera;
        private Pointer pointer;
        
        private IGrabbable currentObject;

        private bool isGrabbing = false;
        
        private void Awake()
        {
            camera = Camera.main;
            pointer = Pointer.current;
        }

        private void Update()
        {
            if (!isGrabbing) RaycastUpdate();
            else GrabUpdate();
            
            if (currentObject != null)
            {
                isGrabbing = pointer.press.isPressed;
                if (!isGrabbing) CheckDropInteraction();
            }
        }

        private void CheckDropInteraction()
        {
            currentObject.OnDrop();
            
            var list = new List<Collider2D>();
            Physics2D.GetContacts(currentObject.ContactCollider, list);

            var firstPrio = list
                .Where(x => x.transform.TryGetComponent(out IDropTarget _))
                .OrderBy(x => x.transform.GetComponent<IDropTarget>().Priority)
                .First();
            
            if (firstPrio != null) currentObject.OnDropToObject(firstPrio.gameObject);
        }

        private void GrabUpdate()
        {
            var pos = pointer.position.ReadValue();
            var worldPos = camera.ScreenToWorldPoint(pos);
            currentObject.Transform.position = new Vector3(worldPos.x, worldPos.y, 0);
        }

        private void RaycastUpdate()
        {
            var pos = pointer.position.ReadValue();
            var ray = camera.ScreenPointToRay(pos);
            
            var hit = Physics2D.GetRayIntersection(ray);
            
            //if (hit) Debug.Log(hit.transform.name);
            
            if (!hit || !hit.transform.gameObject.TryGetComponent<GiftObject>(out var giftObject))
            {
                ResetCurrent();
                return;
            }
            
            currentObject = giftObject;
        }

        private void ResetCurrent()
        {
            currentObject = null;
        }
    }
}