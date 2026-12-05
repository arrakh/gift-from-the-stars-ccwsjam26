using System;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GiftGame
{
    public class GiftObject : MonoBehaviour, IGrabbable
    {
        [SerializeField] private string giftId;
        [SerializeField] private Collider2D contactCollider;
        
        public string GiftId => giftId;
        public Transform Transform => transform;
        public Collider2D ContactCollider => contactCollider;

        public void OnDrop()
        {
                    
        }

        public void OnDropToObject(GameObject obj)
        {
            
        }
    }
}