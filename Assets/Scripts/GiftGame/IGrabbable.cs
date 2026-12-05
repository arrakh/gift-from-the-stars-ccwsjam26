using UnityEngine;

namespace GiftGame
{
    public interface IGrabbable
    {
        public Transform Transform { get; }
        public Collider2D ContactCollider { get; }
        public void OnDrop();
        public void OnDropToObject(GameObject obj);
    }
}