using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ITKamianets.Engine.UI
{
	/// <summary>Small drawing helpers for screens: a runtime circle sprite, a rectangle's place on the screen, and quitting.</summary>
	public static class UiShapes
	{
		static Sprite _filledCircle;
		static Sprite _ringCircle;

		/// <summary>A white disc or ring sprite (128 px), made at run time so no image file is needed, once and shared. Tint it with the Image colour.</summary>
		public static Sprite Circle(bool filled)
		{
			var cached = filled ? _filledCircle : _ringCircle;
			if (cached != null) return cached;
			var made = MakeCircle(filled);
			if (filled) _filledCircle = made;
			else _ringCircle = made;
			return made;
		}

		static Sprite MakeCircle(bool filled)
		{
			const int size = 128;
			var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
			var centre = (size - 1) * 0.5f;
			for (var y = 0; y < size; y++)
				for (var x = 0; x < size; x++)
				{
					var d = Mathf.Sqrt((x - centre) * (x - centre) + (y - centre) * (y - centre)) / centre;
					var a = filled ? Mathf.Clamp01((1f - d) * 20f) : Mathf.Clamp01((1f - d) * 20f) * Mathf.Clamp01((d - 0.82f) * 20f);
					texture.SetPixel(x, y, new Color(1f, 1f, 1f, a));
				}
			texture.Apply();
			var sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
			sprite.name = filled ? "Circle" : "Ring";
			return sprite;
		}

		/// <summary>Where a rectangle is on the screen, in pixels (for an overlay canvas); tests use it to drive a real mouse across a panel.</summary>
		public static Rect ScreenRect(RectTransform rect)
		{
			var corners = new Vector3[4];
			rect.GetWorldCorners(corners);
			return new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y);
		}

		/// <summary>Leaves the game (stops play mode in the editor).</summary>
		public static void Quit()
		{
#if UNITY_EDITOR
			UnityEditor.EditorApplication.isPlaying = false;
#else
			Application.Quit();
#endif
		}
	}

	/// <summary>Draws a polyline on a panel from pooled rectangles (in panel units, 0 to 1 on both axes, y up), so a path needs no mesh or texture.</summary>
	public sealed class LineDrawer
	{
		readonly RectTransform _panel;
		readonly Color _colour;
		readonly float _thickness;
		readonly Sprite _dot;
		readonly List<RectTransform> _segments = new List<RectTransform>();
		readonly List<RectTransform> _dots = new List<RectTransform>();

		public LineDrawer(RectTransform panel, Color colour, float thickness, Sprite dot)
		{
			_panel = panel;
			_colour = colour;
			_thickness = thickness;
			_dot = dot;
		}

		public void Clear()
		{
			foreach (var s in _segments) s.gameObject.SetActive(false);
			foreach (var d in _dots) d.gameObject.SetActive(false);
		}

		RectTransform Get(List<RectTransform> pool, int index, Sprite sprite)
		{
			while (pool.Count <= index)
			{
				var go = new GameObject("Seg", typeof(RectTransform), typeof(Image));
				go.transform.SetParent(_panel, false);
				var rect = (RectTransform)go.transform;
				rect.anchorMin = rect.anchorMax = Vector2.zero;
				var image = go.GetComponent<Image>();
				image.color = _colour;
				image.raycastTarget = false;
				if (sprite != null) image.sprite = sprite;
				pool.Add(rect);
			}
			pool[index].gameObject.SetActive(true);
			return pool[index];
		}

		public void Set(IList<Vector2> points)
		{
			Clear();
			var width = _panel.rect.width;
			var height = _panel.rect.height;
			var count = 0;
			for (var i = 1; i < points.Count; i++)
			{
				var a = new Vector2(points[i - 1].x * width, points[i - 1].y * height);
				var b = new Vector2(points[i].x * width, points[i].y * height);
				var delta = b - a;
				var length = delta.magnitude;
				if (length < 0.01f) continue;
				var rect = Get(_segments, count++, null);
				rect.pivot = new Vector2(0f, 0.5f);
				rect.anchoredPosition = a;
				rect.sizeDelta = new Vector2(length + 1f, _thickness);
				rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
			}
			if (points.Count > 0)
			{
				var start = Get(_dots, 0, _dot);
				start.sizeDelta = new Vector2(_thickness * 1.8f, _thickness * 1.8f);
				start.pivot = new Vector2(0.5f, 0.5f);
				start.anchoredPosition = new Vector2(points[0].x * width, points[0].y * height);
			}
		}
	}
}
