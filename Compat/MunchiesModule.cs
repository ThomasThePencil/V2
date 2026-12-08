using System;
using Terraria;
using Terraria.ModLoader;
using V2.Items.Voraria.Accessories.Thingymajigs;
using V2.Items.Voraria.Consumables.PermanentUpgrades;
using V2.PlayerHandling;

namespace V2.Compat
{
	public class MunchiesModule : CompatibilityModule
	{
		public override string CompatModName => "Munchies";

		private void Add1UseConsu<TItem>(string upgradeName = null) where TItem : class
			=> CompatMod.Call("AddSingleConsumable", V2.Instance, "1.4.2", ModContent.GetInstance<TItem>(), "player", CheckForUpgrade(upgradeName ?? typeof(TItem).Name), null, null);

		public override string LoadText => "Giving adventurers a case of the munchies...";
		public override void LoadModule()
		{
			Add1UseConsu<PureSwallowBoost1>("PureSwallow1");
			Add1UseConsu<BiomeCorruptionThingy>("Thingy_BiomeCorruption");
			Add1UseConsu<BiomeCrimsonThingy>("Thingy_BiomeCrimson");
			Add1UseConsu<BiomeDesertThingy>("Thingy_BiomeDesert");
			Add1UseConsu<BiomeDungeonThingy>("Thingy_BiomeDungeon");
			Add1UseConsu<BiomeForestThingy>("Thingy_BiomeForest");
			Add1UseConsu<BiomeHallowThingy>("Thingy_BiomeHallow");
			Add1UseConsu<BiomeJungleThingy>("Thingy_BiomeJungle");
			Add1UseConsu<BiomeMushroomThingy>("Thingy_BiomeMushroom");
			Add1UseConsu<BiomeOceanThingy>("Thingy_BiomeOcean");
			Add1UseConsu<BiomeShimmerThingy>("Thingy_BiomeShimmer");
			Add1UseConsu<BiomeSkyThingy>("Thingy_BiomeSky");
			Add1UseConsu<BiomeSnowThingy>("Thingy_BiomeSnow");
			Add1UseConsu<BiomeUnderworldThingy>("Thingy_BiomeUnderworld");
		}

		public override string UnloadText => "Curing adventurers by stuffing them silly...";
		public override void UnloadModule()
		{

		}

		private static Func<bool> CheckForUpgrade(string upgrade) => () => Main.LocalPlayer.AsPred().PermanentUpgradesGained.TryGetValue(upgrade, out bool hasUpgrade) && hasUpgrade;

	}
}
