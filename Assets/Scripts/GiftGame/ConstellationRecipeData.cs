using System;
using System.Collections.Generic;
using UnityEngine;

namespace GiftGame
{
    [Serializable]
    public struct ConstellationRecipeData
    {
        public List<string> recipe;
		public GameObject giftPrefab;
    }
}