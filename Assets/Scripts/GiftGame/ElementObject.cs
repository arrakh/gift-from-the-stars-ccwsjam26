using UnityEngine;

namespace GiftGame
{
    public class ElementObject : MonoBehaviour
    {
        [SerializeField] private string ingredientId;

        public string IngredientId => ingredientId;
    }
}