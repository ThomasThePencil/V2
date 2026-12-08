using Terraria.ModLoader;

namespace V2.Compat
{
	/// <summary>
	/// A compatibility module; a module for crossmod compatibility.<br/>
	/// We use these extensively with VSC to curate how certain mods interact with it, fixing bugs and making changes where desired.<br/>
	/// </summary>
	public abstract class CompatibilityModule : ModType
	{
		protected sealed override void Register()
		{
			ModTypeLookup<CompatibilityModule>.Register(this);

			CompatibilityModuleHandler.RegisterCompatModule(this);
		}
		/// <summary>
		/// The internal name of the mod which this module handles compatibility for.<br/>
		/// </summary>
		public abstract string CompatModName { get; }
		/// <summary>
		/// The mod which this module handles compatibility for, automagically fetched using <see cref="CompatModName"/>.<br/>
		/// </summary>
		public Mod CompatMod
		{
			get
			{
				if (ModLoader.TryGetMod(CompatModName, out Mod targetMod))
					return targetMod;

				return null;
			}
		}

		/// <summary>
		/// This module's primary loading text.<br/>
		/// Leave blank to use a generic load text.<br/>
		/// Annoyingly, cannot be localized.<br/>
		/// </summary>
		public virtual string LoadText => null;
		/// <summary>
		/// This module's primary unloading text.<br/>
		/// Leave blank to use a generic unload text.<br/>
		/// Annoyingly, cannot be localized.<br/>
		/// </summary>
		public virtual string UnloadText => null;

		/// <summary>
		/// Lets you do things when loading this module.<br/>
		/// Typically, you'll want to do everything you need to do on load here --- set up detours and hooks, change around recipes, the whole nine-and-a-half yards.<br/>
		/// </summary>
		public abstract void LoadModule();

		/// <summary>
		/// Lets you do things when unloading this module.<br/>
		/// Generally, you'll need to undo any detours/hooks you set up here.<br/>
		/// </summary>
		public abstract void UnloadModule();
	}
}
