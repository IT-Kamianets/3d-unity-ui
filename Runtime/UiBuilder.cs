using System;
using System.Globalization;
using ITKamianets.Engine.Input;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace ITKamianets.Engine.UI
{
	/// <summary>
	/// Builds a game's screens in code with plain uGUI. Everything is placed by anchors (0 to 1 of the parent),
	/// so a layout looks the same at any resolution. The game decides what the screens show and says; this only
	/// makes the rectangles, text, bars and buttons.
	/// </summary>
	public sealed class UiBuilder
	{
		public Font Font { get; set; }

		/// <summary>The colours and sizes used by <see cref="Button"/>. Change them before building.</summary>
		public Color ButtonColour = new Color(0.2f, 0.17f, 0.28f, 1f);
		public Color ButtonHighlight = new Color(1f, 0.92f, 0.65f);
		public Color ButtonSelected = new Color(1f, 0.85f, 0.45f);
		public Color ButtonPressed = new Color(0.8f, 0.65f, 0.3f);
		public int ButtonFontSize = 38;

		public UiBuilder()
		{
			Font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		}

		/// <summary>A full-screen overlay canvas that scales with the screen (reference 1920 by 1080).</summary>
		public static Canvas CreateCanvas(Transform parent, string name = "HudCanvas")
		{
			var canvasObject = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
			canvasObject.transform.SetParent(parent, false);
			var canvas = canvasObject.GetComponent<Canvas>();
			canvas.renderMode = RenderMode.ScreenSpaceOverlay;
			var scaler = canvasObject.GetComponent<CanvasScaler>();
			scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
			scaler.referenceResolution = new Vector2(1920f, 1080f);
			scaler.matchWidthOrHeight = 0.5f;
			return canvas;
		}

		/// <summary>Makes sure clicks and keys reach the buttons: an event system whose actions come from <see cref="EngineInput"/>.</summary>
		public static void EnsureEventSystem(Transform parent)
		{
			if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;
			var system = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
			system.transform.SetParent(parent, false);
			var module = system.GetComponent<InputSystemUIInputModule>();
			var ui = EngineInput.Default.UI;
			module.actionsAsset = EngineInput.Default.Asset;
			module.point = InputActionReference.Create(ui.Point);
			module.leftClick = InputActionReference.Create(ui.Click);
			module.scrollWheel = InputActionReference.Create(ui.ScrollWheel);
			module.move = InputActionReference.Create(ui.Navigate);
			module.submit = InputActionReference.Create(ui.Submit);
			module.cancel = InputActionReference.Create(ui.Cancel);
		}

		/// <summary>A coloured rectangle between two anchors.</summary>
		public static GameObject Box(string name, Transform parent, Vector2 min, Vector2 max, Color colour)
		{
			var box = new GameObject(name, typeof(RectTransform), typeof(Image));
			box.transform.SetParent(parent, false);
			var rect = (RectTransform)box.transform;
			rect.anchorMin = min;
			rect.anchorMax = max;
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			box.GetComponent<Image>().color = colour;
			return box;
		}

		/// <summary>
		/// A bar between two anchors. Returns the fill, which starts full; show a value with
		/// <see cref="SetFill"/> (0 to 1).
		/// </summary>
		public static Image Bar(string name, Transform parent, Vector2 min, Vector2 max, Color colour)
		{
			var back = Box(name + "Back", parent, min, max, new Color(0f, 0f, 0f, 0.55f));
			var fill = Box(name + "Fill", back.transform, Vector2.zero, Vector2.one, colour);
			return fill.GetComponent<Image>();
		}

		/// <summary>A text label. With <paramref name="wrap"/> long text wraps inside its box instead of running past it.</summary>
		public Text Label(string name, Transform parent, string text, int size, TextAnchor anchor, Vector2 min, Vector2 max, Color colour, bool wrap = false)
		{
			var label = new GameObject(name, typeof(RectTransform), typeof(Text));
			label.transform.SetParent(parent, false);
			var rect = (RectTransform)label.transform;
			rect.anchorMin = min;
			rect.anchorMax = max;
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			var component = label.GetComponent<Text>();
			component.font = Font;
			component.fontSize = size;
			component.alignment = anchor;
			component.color = colour;
			component.text = text;
			component.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow;
			component.verticalOverflow = VerticalWrapMode.Overflow;
			component.raycastTarget = false;
			return component;
		}

		public Button Button(string text, Transform parent, Vector2 min, Vector2 max, Action onClick)
		{
			var box = Box(text, parent, min, max, ButtonColour);
			var button = box.AddComponent<Button>();
			var colours = button.colors;
			colours.normalColor = Color.white;
			colours.highlightedColor = ButtonHighlight;
			colours.selectedColor = ButtonSelected;
			colours.pressedColor = ButtonPressed;
			button.colors = colours;
			button.onClick.AddListener(() => onClick());
			Label("Text", box.transform, text, ButtonFontSize, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Color.white);
			return button;
		}

		/// <summary>Sets a bar made by <see cref="Bar"/> to a fraction (0 to 1).</summary>
		public static void SetFill(Image fill, float fraction)
		{
			fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(fraction), 1f);
		}

		/// <summary>Changes a label's text only when it differs, so a screen redrawn every frame makes no garbage.</summary>
		public static void SetText(Text label, string value)
		{
			if (label.text != value) label.text = value;
		}

		/// <summary>Highlights the first button of a screen, so the keyboard or a gamepad can use it at once.</summary>
		public static void Select(GameObject screen)
		{
			if (EventSystem.current == null) return;
			var button = screen != null ? screen.GetComponentInChildren<Button>() : null;
			EventSystem.current.SetSelectedGameObject(button != null ? button.gameObject : null);
		}

		/// <summary>Minutes and seconds with a tenth, for example <c>1:05.3</c>.</summary>
		public static string FormatTime(float seconds)
		{
			// Rounded to tenths first, so 59.96 s is "1:00.0" and never "0:60.0"; the same on every language setting.
			var tenths = (long)Math.Round(Math.Max(0f, seconds) * 10.0, MidpointRounding.AwayFromZero);
			var minutes = tenths / 600;
			var rest = tenths % 600;
			return minutes.ToString(CultureInfo.InvariantCulture) + ":" + (rest / 10).ToString("00", CultureInfo.InvariantCulture) + "." + (rest % 10).ToString(CultureInfo.InvariantCulture);
		}
	}
}
