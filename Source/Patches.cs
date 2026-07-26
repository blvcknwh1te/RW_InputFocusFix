using HarmonyLib;
using UnityEngine;
using Verse;

namespace InputFocusFix;

[HarmonyPatch(typeof(Widgets))]
internal static class Patch_Widgets_TextInputs
{
	[HarmonyPatch(nameof(Widgets.TextField), typeof(Rect), typeof(string))]
	[HarmonyPrefix]
	private static void TextField_Prefix(string text, out FocusProbe __state)
	{
		__state = FocusProbe.Capture(text);
	}

	[HarmonyPatch(nameof(Widgets.TextField), typeof(Rect), typeof(string))]
	[HarmonyPostfix]
	private static void TextField_Postfix(Rect rect, FocusProbe __state, string __result)
	{
		__state.HandleEdit(rect, __result);
	}

	[HarmonyPatch(nameof(Widgets.TextArea), typeof(Rect), typeof(string), typeof(bool))]
	[HarmonyPrefix]
	private static void TextArea_Prefix(string text, out FocusProbe __state)
	{
		__state = FocusProbe.Capture(text);
	}

	[HarmonyPatch(nameof(Widgets.TextArea), typeof(Rect), typeof(string), typeof(bool))]
	[HarmonyPostfix]
	private static void TextArea_Postfix(Rect rect, FocusProbe __state, string __result)
	{
		__state.HandleEdit(rect, __result);
	}
}

/// <summary>
/// TextFieldNumeric → SetNextControlName + TextField; отдельный патч не нужен.
/// Здесь только поздний refocus после отрисовки окна (типичный момент потери фокуса).
/// </summary>
[HarmonyPatch(typeof(WindowStack), nameof(WindowStack.WindowStackOnGUI))]
internal static class Patch_WindowStack_LateRefocus
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		InputFocusGuard.TickLate();
	}
}

internal readonly struct FocusProbe
{
	private readonly string _textBefore;
	private readonly string _focusedBefore;

	private FocusProbe(string textBefore, string focusedBefore)
	{
		_textBefore = textBefore;
		_focusedBefore = focusedBefore;
	}

	public static FocusProbe Capture(string? text)
	{
		return new FocusProbe(text ?? "", GUI.GetNameOfFocusedControl() ?? "");
	}

	public void HandleEdit(Rect rect, string? textAfter)
	{
		if (InputFocusFixMod.Settings is not { enabled: true })
			return;

		string after = textAfter ?? "";
		if (_textBefore == after)
			return;

		string focused = GUI.GetNameOfFocusedControl() ?? "";
		if (string.IsNullOrEmpty(focused))
			focused = _focusedBefore;
		if (string.IsNullOrEmpty(focused))
			return;

		InputFocusGuard.NotifyTyping(focused, rect);

		if (GUI.GetNameOfFocusedControl() != focused)
			GUI.FocusControl(focused);
	}
}
