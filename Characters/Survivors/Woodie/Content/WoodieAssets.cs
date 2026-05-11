using RoR2;
using UnityEngine;
using WoodieMod.Modules;
using System;
using RoR2.Projectile;
using UnityEngine.AddressableAssets;
using R2API;
using UnityEngine.Networking;

namespace WoodieMod.Survivors.Woodie
{
    public static class WoodieAssets
    {
        private static AssetBundle _assetBundle;
        public static GameObject WereMeters;

        public static void Init(AssetBundle assetBundle)
        {
            _assetBundle = assetBundle;

            CreateEffects();

            CreateProjectiles();

            WereMeters = _assetBundle.LoadAsset<GameObject>("WereFormUI");
        }

        #region effects
        private static void CreateEffects()
        {

        }
        #endregion effects

        #region projectiles
        private static void CreateProjectiles()
        {

        }
        #endregion projectiles
    }
}
