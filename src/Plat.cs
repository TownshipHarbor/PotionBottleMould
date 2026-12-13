using System;
using System.Collections.Generic;
using Alta;
using Alta.Caves;
using Alta.Inventory;
using Alta.Networking;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PotionBottleMould
{
    internal static class Plat
    {
        internal static T Find<T>(uint hash) where T : HashedGeneralValue<T>
        {
            HashedGeneralValue<T>.CheckItems();
            Il2CppSystem.Collections.Generic.Dictionary<uint, T> items = HashedGeneralValue<T>.items;
            return items != null && items.ContainsKey(hash) ? items[hash] : null;
        }

        internal static T Need<T>(uint hash) where T : HashedGeneralValue<T>
        {
            T value = Find<T>(hash);
            if (value == null)
                throw new InvalidOperationException("the game has no " + typeof(T).Name + " " + hash);
            return value;
        }

        internal static T LoadAsset<T>(AssetBundle bundle, string name) where T : Object
        {
            Object o = bundle.LoadAsset(name, Il2CppType.Of<T>());
            return o == null ? null : o.TryCast<T>();
        }

        internal static T Add<T>(GameObject go) where T : Component
        {
            Component c = go.AddComponent(Il2CppType.Of<T>());
            return c == null ? null : c.TryCast<T>();
        }

        internal static void SetUpNetworkEntityBehaviour(NetworkEntityBehaviour networkEntityBehaviour, NetworkEntity networkEntity)
        {
            networkEntityBehaviour.entity = networkEntity;
            Il2CppReferenceArray<MonoBehaviour> old = networkEntity.networkEntityBehaviours;
            int n = old == null ? 0 : old.Length;
            Il2CppReferenceArray<MonoBehaviour> behaviours = Refs<MonoBehaviour>(n + 1);
            for (int i = 0; i < n; i++)
                behaviours[i] = old[i];
            behaviours[n] = networkEntityBehaviour;
            networkEntity.networkEntityBehaviours = behaviours;
        }

        internal static List<string> Behaviours(NetworkEntity networkEntity)
        {
            List<string> names = new List<string>();
            Il2CppReferenceArray<MonoBehaviour> behaviours = networkEntity.networkEntityBehaviours;
            if (behaviours != null)
            {
                for (int i = 0; i < behaviours.Length; i++)
                    names.Add(behaviours[i] == null ? "null" : behaviours[i].GetIl2CppType().Name);
            }
            return names;
        }

        static Il2CppReferenceArray<T> Refs<T>(int n) where T : Il2CppSystem.Object
        {
            Il2CppSystem.Array made = Il2CppSystem.Array.CreateInstance(Il2CppType.Of<T>(), n);
            if (made == null)
                throw new InvalidOperationException("could not make an array of " + n + " " + typeof(T).Name);
            return new Il2CppReferenceArray<T>(made.Pointer);
        }

        internal static Il2CppReferenceArray<Renderer> Renderers(GameObject go, string name)
        {
            Il2CppArrayBase<Component> found = go.GetComponentsInChildren(Il2CppType.Of<Renderer>());
            List<Renderer> named = new List<Renderer>();
            for (int i = 0; found != null && i < found.Length; i++)
            {
                Renderer r = found[i].TryCast<Renderer>();
                if (r != null && r.gameObject.name == name)
                    named.Add(r);
            }
            Il2CppReferenceArray<Renderer> renderers = Refs<Renderer>(named.Count);
            for (int i = 0; i < named.Count; i++)
                renderers[i] = named[i];
            return renderers;
        }

        internal static int Count(Il2CppReferenceArray<Renderer> renderers) => renderers == null ? 0 : renderers.Length;

        internal static void SetPhysicalMaterialPart(PhysicalMaterialPart part, PhysicalMaterial physicalMaterial, PhysicalMaterialChannel channel, Distribution distribution, Il2CppReferenceArray<Renderer> renderers)
        {
            part.physicalMaterial = physicalMaterial;
            part.materialChannel = channel;
            part.materialDistribution = distribution;
            part.renderers = renderers;
        }

        internal static Il2CppReferenceArray<Renderer> PartRenderers(PhysicalMaterialPart part) => part.renderers;

        internal static Distribution PartDistribution(PhysicalMaterialPart part) => part.materialDistribution;

        internal static PhysicalMaterialChannel PartChannel(PhysicalMaterialPart part) => part.materialChannel;

        internal static NetworkPrefab Prefab(uint hash)
        {
            try
            {
                return PrefabManager.GetPrefab(hash);
            }
            catch (Exception)
            {
                return null;
            }
        }

        internal static bool InPressFilter(Item item)
        {
            foreach (Object o in Resources.FindObjectsOfTypeAll(Il2CppType.Of<PickupDockSettings>()))
            {
                PickupDockSettings s = o == null ? null : o.TryCast<PickupDockSettings>();
                if (s == null || s.name != "Mould Press Input Dock Standard")
                    continue;
                var included = s.IncludedItems;
                for (int n = 0; included != null && n < included.Count; n++)
                {
                    Item i = included[n];
                    if (i != null && i.Hash == item.Hash)
                        return true;
                }
                return false;
            }
            return false;
        }

        internal static void Keep(Object o)
        {
            if (o != null)
                o.hideFlags |= HideFlags.DontUnloadUnusedAsset;
        }
    }
}
