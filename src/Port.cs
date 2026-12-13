using System;
using System.Reflection;
using Alta.Inventory;
using Alta.Networking;
using MelonLoader;
using SyncLib.Items;
using UnityEngine;

namespace PotionBottleMould
{
    internal static class Port
    {
        internal const string Version = "1.0.0";

        internal const string Release = "v2";

        internal const string Resource = "PotionBottleMould.Resources.!potionbottlemould";

        internal const uint PotionMediumPrefab = 23644u;

        internal const string Build = "Quest";

        static MelonLogger.Instance log;
        static bool done;

        internal static bool Init(MelonLogger.Instance logger)
        {
            log = logger;
            Info(Build + " build of CGNik's PotionBottleMould " + Release + ", player side only");
            return true;
        }

        internal static bool FirstTime()
        {
            if (done)
                return false;
            done = true;
            return true;
        }

        internal static AssetBundle Bundle()
        {
            AssetBundle bundle = NetworkPrefabRegistry.LoadAssetBundle(Assembly.GetExecutingAssembly(), Resource);
            if (bundle == null)
                throw new InvalidOperationException("the mould bundle did not load");
            return bundle;
        }

        internal static NetworkPrefab PotionMedium()
        {
            NetworkPrefab prefab = Plat.Prefab(PotionMediumPrefab);
            if (prefab == null)
                throw new InvalidOperationException("the game has no prefab " + PotionMediumPrefab + " (Potion Medium)");
            Plat.Keep(prefab.gameObject);
            return prefab;
        }

        internal static MouldDefinition Mould(AssetBundle bundle, string name)
        {
            MouldDefinition definition = Plat.LoadAsset<MouldDefinition>(bundle, name);
            if (definition == null)
                throw new InvalidOperationException("the bundle has no mould definition named " + name);
            Plat.Keep(definition);
            Plat.Keep(definition.Graphic);
            return definition;
        }

        internal static void Report(NetworkPrefab prefab, PhysicalMaterialPart part, MouldDefinition mould, Item item)
        {
            PhysicalMaterial material = part.PhysicalMaterial;
            Info("Potion Medium " + prefab.Hash + " behaviours " + string.Join(",", Plat.Behaviours(prefab.Entity).ToArray()));
            Info("glass part: " + (material == null ? "no material" : material.name + " " + material.Hash) + ", channel " + Plat.PartChannel(part)
                + ", " + Plat.Count(Plat.PartRenderers(part)) + " flask renderer(s), distribution " + (Plat.PartDistribution(part) == null ? "none" : Plat.PartDistribution(part).name));
            if (Plat.Count(Plat.PartRenderers(part)) == 0)
                Error("no renderer named potion_medium_flask_01 on Potion Medium, so glass potion bottles keep the vanilla look");
            ItemSet allowed = mould.AllowedMaterials;
            Info("mould " + mould.name + " " + mould.Hash + ": product " + (mould.Product == null ? "none" : mould.Product.name) + ", allowed " + (allowed == null ? "none" : allowed.name)
                + ", graphic " + (mould.Graphic == null ? "none" : mould.Graphic.name) + ", cost " + mould.Cost);
            bool pressed = Plat.InPressFilter(item);
            Info("Potion Medium in the standard mould press filter: " + (pressed ? "yes" : "no"));
            if (!pressed)
                Error("the mould press refuses potion bottles on this headset: CustomRecipesAPI must be 1.2.0 (CGNik's v14) or newer");
        }

        internal static void Info(string message) => log?.Msg(message);

        internal static void Error(string message)
        {
            if (log != null)
                log.Error(message);
            else
                MelonLogger.Error(message);
        }
    }
}
