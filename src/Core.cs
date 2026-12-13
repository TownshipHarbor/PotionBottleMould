using Alta.Inventory;
using Alta.Networking;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(PotionBottleMould.Core), "PotionBottleMould", PotionBottleMould.Port.Version, "CGNik, ported by Shadow", null)]
[assembly: MelonGame("Alta", "Att_Quest")]

namespace PotionBottleMould
{
    public class Core : MelonMod
    {
        public override void OnInitializeMelon()
        {
            if (!Port.Init(LoggerInstance))
                return;
            LoggerInstance.Msg("Initialized.");
            CGNiksCustomResources.Core.SetUpGlassRecipes += SetUpRecipes;
        }

        private void SetUpRecipes()
        {
            if (!Port.FirstTime())
                return;

            AssetBundle assetBundle = Port.Bundle();

            NetworkPrefab networkPrefab_potionMedium = Port.PotionMedium();
            NetworkEntity networkEntity_potionMedium = networkPrefab_potionMedium.Entity;

            PhysicalMaterialPart physicalMaterialPart = Plat.Add<PhysicalMaterialPart>(networkPrefab_potionMedium.gameObject);

            Plat.SetUpNetworkEntityBehaviour(physicalMaterialPart, networkEntity_potionMedium);

            Plat.SetPhysicalMaterialPart(physicalMaterialPart, CGNiksCustomResources.Core.glassPhysicalMaterials[0], PhysicalMaterialChannel.A, CGNiksCustomResources.Core.glassMaterialDistribution, Plat.Renderers(networkPrefab_potionMedium.gameObject, "potion_medium_flask_01"));

            MouldDefinition mouldDefinition = Port.Mould(assetBundle, "Potion Bottle Mould.asset");
            Item item_potionMedium = Plat.Need<Item>(37408u);
            CustomRecipesAPI.Core.SetUpMould(item_potionMedium, mouldDefinition, true, true, false, null, null, CGNiksCustomResources.Core.glassItemSet);

            Port.Report(networkPrefab_potionMedium, physicalMaterialPart, mouldDefinition, item_potionMedium);
        }
    }
}
