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

        public static Avatar WoodieAvatar;
        public static Avatar MooseAvatar;
        public static Avatar GooseAvatar;
        public static Avatar BeaverAvatar;

        public static GameObject ProjectileAxe;

        public static void Init(AssetBundle assetBundle)
        {
            _assetBundle = assetBundle;

            CreateEffects();

            CreateProjectiles();

            WereMeters = _assetBundle.LoadAsset<GameObject>("WereFormUI");

            WoodieAvatar = _assetBundle.LoadAsset<Avatar>("Woodie_ModelAvatar");
            MooseAvatar = _assetBundle.LoadAsset<Avatar>("WereMooseAvatar");
            GooseAvatar = _assetBundle.LoadAsset<Avatar>("GooseRiggedAvatar");
            BeaverAvatar = _assetBundle.LoadAsset<Avatar>("BeaverFormAvatar");

            ProjectileAxe = _assetBundle.LoadAsset<GameObject>("AxeThrow");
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
