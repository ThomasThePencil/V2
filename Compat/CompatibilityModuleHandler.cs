using System.Collections.Generic;

namespace V2.Compat
{
	public static class CompatibilityModuleHandler
	{
		public static List<CompatibilityModule> CompatModules { get; set; } = [];

		public static void RegisterCompatModule(CompatibilityModule module) => CompatModules.Add(module);

		/// <summary>
		/// Loads every applicable compatibility module based on the current mod list.
		/// </summary>
		public static void LoadCompatModules()
		{
			foreach (CompatibilityModule module in CompatModules)
			{
				if (module.CompatMod is null)
					continue;

				V2.Instance.Logger.Info(module.LoadText ?? "Loading compatibility module for" + module.CompatMod.DisplayNameClean + "...");
				module.LoadModule();
			}
		}

		/// <summary>
		/// Loads every applicable compatibility module based on the current mod list.
		/// </summary>
		public static void UnloadCompatModules()
		{
			foreach (CompatibilityModule module in CompatModules)
			{
				if (module.CompatMod is null)
					continue;

				V2.Instance.Logger.Info(module.UnloadText ?? "Unloading compatibility module for" + module.CompatMod.DisplayNameClean + "...");
				module.UnloadModule();
			}
		}
	}
}
