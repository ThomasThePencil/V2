using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.RuntimeDetour;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;
using V2.Core;

namespace V2.Compat
{
	// Before you murder me sign
	// Harmony is a great library and at least give it a try. 
	// -VenomiZeD

	// no, if I wanna learn Harmony I'll go work on Lunch Break of Ruina
	// -Thomas

	// to-do: figure out how to make this module function w/o the need for a weakReference
	// -Thomas
	[JITWhenModsEnabled("WeaponDisplay")]
	public class ArmamentDisplayModule : CompatibilityModule
	{
		public override string CompatModName => "WeaponDisplay";
		private delegate bool orig_PreDrawInWorld(WeaponDisplay.ItemInWorld.ItemLight self, Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI);
		internal static Hook WeaponDisplay_ItemInWorld_ItemLightHook;
		private static readonly MethodInfo WeaponDisplay_ItemInWorld_ItemLight_MethodInfo =
			typeof(WeaponDisplay.ItemInWorld.ItemLight).GetMethod("PreDrawInWorld");

		public override string LoadText => "Putting more armaments on full-view display...";
		public override void LoadModule()
		{
			V2.Instance.Logger.Info("Reminding the world that light doesn't shine through guts...");
			WeaponDisplay_ItemInWorld_ItemLightHook = new Hook(WeaponDisplay_ItemInWorld_ItemLight_MethodInfo, (orig_PreDrawInWorld orig, WeaponDisplay.ItemInWorld.ItemLight self, Item item, SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI) =>
			{
				if (item.CurrentCaptor() is null)
					return orig(self, item, spriteBatch, lightColor, alphaColor, ref rotation, ref scale, whoAmI);

				return false;
			});
			WeaponDisplay_ItemInWorld_ItemLightHook.Apply();
		}

		public override string UnloadText => "Moving some armaments to intestinal display...";
		public override void UnloadModule()
		{
			V2.Instance.Logger.Info("Letting the world have its way with light shining through guts...");
			WeaponDisplay_ItemInWorld_ItemLightHook?.Undo();
			WeaponDisplay_ItemInWorld_ItemLightHook = null;
		}
	}
}