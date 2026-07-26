using UnityEngine;
using Verse;

namespace InputFocusFix;

/// <summary>
/// Кратко держит именованный TextField/TextArea после ввода, если IMGUI сбросил фокус
/// из‑за перестройки контролов (фильтр/hide). Не залипает при клике мимо / Escape / смене поля.
/// </summary>
internal static class InputFocusGuard
{
	private const int ProtectFrames = 12;

	private static string? _control;
	private static Rect _rect;
	private static int _windowId = int.MinValue;
	private static int _protectUntilFrame = -1;

	public static void NotifyTyping(string controlName, Rect rect)
	{
		if (string.IsNullOrEmpty(controlName))
			return;

		_control = controlName;
		_rect = rect;
		_windowId = Find.WindowStack?.currentlyDrawnWindow?.ID ?? int.MinValue;
		_protectUntilFrame = Time.frameCount + ProtectFrames;

		if (InputFocusFixMod.Settings.debugLogging)
			Log.Message($"[InputFocusFix] arm '{controlName}' until frame {_protectUntilFrame}");
	}

	public static void TickLate()
	{
		if (_control == null || InputFocusFixMod.Settings is not { enabled: true })
			return;

		if (IsIntentionalLeave())
		{
			Disarm("leave");
			return;
		}

		if (!WindowStillValid())
		{
			Disarm("window");
			return;
		}

		string focused = GUI.GetNameOfFocusedControl();
		if (focused == _control)
		{
			if (Time.frameCount >= _protectUntilFrame)
				Disarm("idle");
			return;
		}

		// Другое именованное поле получило фокус — сознательный переход
		if (!string.IsNullOrEmpty(focused))
		{
			Disarm("other");
			return;
		}

		if (Time.frameCount > _protectUntilFrame)
		{
			Disarm("expired");
			return;
		}

		GUI.FocusControl(_control);
		if (InputFocusFixMod.Settings.debugLogging)
			Log.Message($"[InputFocusFix] refocus '{_control}'");
	}

	private static bool IsIntentionalLeave()
	{
		Event ev = Event.current;
		if (ev == null)
			return false;

		if (ev.type == EventType.KeyDown && ev.keyCode == KeyCode.Escape)
			return true;

		if (ev.type == EventType.MouseDown && !_rect.Contains(ev.mousePosition))
			return true;

		return false;
	}

	private static bool WindowStillValid()
	{
		if (_windowId == int.MinValue)
			return true;

		WindowStack? stack = Find.WindowStack;
		if (stack == null)
			return false;

		for (int i = 0; i < stack.Count; i++)
		{
			if (stack[i].ID == _windowId)
				return true;
		}

		return false;
	}

	private static void Disarm(string reason)
	{
		if (InputFocusFixMod.Settings.debugLogging && _control != null)
			Log.Message($"[InputFocusFix] disarm '{_control}' ({reason})");
		_control = null;
		_protectUntilFrame = -1;
	}
}
