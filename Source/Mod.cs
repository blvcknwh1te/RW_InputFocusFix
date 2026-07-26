using HarmonyLib;
using UnityEngine;
using Verse;

namespace InputFocusFix;

public class InputFocusFixMod : Mod
{
	public static InputFocusFixSettings Settings = null!;

	public InputFocusFixMod(ModContentPack content) : base(content)
	{
		Settings = GetSettings<InputFocusFixSettings>();
	}

	public override string SettingsCategory() => "InputFocusFix_SettingsCategory".Translate();

	public override void DoSettingsWindowContents(Rect inRect)
	{
		var list = new Listing_Standard();
		list.Begin(inRect);

		list.CheckboxLabeled("InputFocusFix_Enabled".Translate(), ref Settings.enabled,
			"InputFocusFix_EnabledTip".Translate());
		list.CheckboxLabeled("InputFocusFix_DebugLogging".Translate(), ref Settings.debugLogging,
			"InputFocusFix_DebugLoggingTip".Translate());

		list.End();
		base.DoSettingsWindowContents(inRect);
	}
}

public class InputFocusFixSettings : ModSettings
{
	public bool enabled = true;
	public bool debugLogging;

	public override void ExposeData()
	{
		Scribe_Values.Look(ref enabled, "enabled", true);
		Scribe_Values.Look(ref debugLogging, "debugLogging", false);
	}
}

[StaticConstructorOnStartup]
public static class InputFocusFixBootstrap
{
	static InputFocusFixBootstrap()
	{
		new Harmony("local.InputFocusFix").PatchAll();
		Log.Message("[InputFocusFix] active (universal typing refocus).");
	}
}
