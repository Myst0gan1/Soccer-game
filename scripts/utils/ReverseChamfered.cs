using Godot;
using System;
using System.Collections.Generic;
namespace utils;

[Tool]

public partial class ReverseChamfered : Control
{
	

	private ColorRect cardRect = null!;
	
	private ShaderMaterial cardMat = null!;
	

	// Card properties
	private Vector2 bounds = new(500, 500);
	private float cutSize = 20f;
	private float smoothness = 2f;
	private float angle = 0.7854f;
	private Texture2D? overlayTexture;
	private float textureOpacity = 0.5f;
	private Color cardColor = Colors.White;

	

	[ExportGroup("Card")]
	[Export]
	public Vector2 Bounds
	{
		get => bounds;
		set => SetProperty(ref bounds, value, UpdateShaders);
	}

	[Export(PropertyHint.Range, "0,1000,0.1")]
	public float CutSize
	{
		get => cutSize;
		set => SetProperty(ref cutSize, Mathf.Max(0f, value), UpdateShaders);
	}

	[Export(PropertyHint.Range, "0,100,0.1")]
	public float Smoothness
	{
		get => smoothness;
		set => SetProperty(ref smoothness, Mathf.Max(0f, value), UpdateShaders);
	}

	[Export(PropertyHint.Range, "0.001,3.14159,0.001")]
	public float Angle
	{
		get => angle;
		set => SetProperty(ref angle, Mathf.Clamp(value, 0.001f, Mathf.Pi), UpdateShaders);
	}

	[Export]
	public Texture2D? OverlayTexture
	{
		get => overlayTexture;
		set => SetProperty(ref overlayTexture, value, UpdateShaders);
	}

	[Export(PropertyHint.Range, "0,1,0.01")]
	public float TextureOpacity
	{
		get => textureOpacity;
		set => SetProperty(ref textureOpacity, Mathf.Clamp(value, 0f, 1f), UpdateShaders);
	}

	[Export]
	public Color Color
	{
		get => cardColor;
		set
		{
			SetProperty(ref cardColor, value, UpdateShaders);
		}
	}

	

	public override void _Ready()
	{
		InitializeNodes();
		EnsureUniqueShaders();
		UpdateShaders();
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized && cardMat != null)
		{
			cardMat.SetShaderParameter("rect_size", Size);
		}
	}

	private void InitializeNodes()
	{
		cardRect = GetNode<ColorRect>("Card");

		if (cardRect.Material is not ShaderMaterial cMat)
			throw new InvalidOperationException("Card must have a ShaderMaterial");

		cardMat = cMat;
	}

	private void UpdateShaders()
	{
		if (!IsInsideTree()) return;

		if (cardRect == null )
		{
			InitializeNodes();
			EnsureUniqueShaders();
		}

		CustomMinimumSize = bounds;
		cardRect!.CustomMinimumSize = bounds;

		SetCardShaderParameters();
	}

	private void SetCardShaderParameters()
	{
		cardMat.SetShaderParameter("cut_size", cutSize);
		cardMat.SetShaderParameter("chamfer_smoothness", smoothness);
		cardMat.SetShaderParameter("bg_color", cardColor);
		cardMat.SetShaderParameter("bevel_angle", angle);
		cardMat.SetShaderParameter("rect_size", Size);
		cardMat.SetShaderParameter("enable_texture_overlay", overlayTexture != null);
		cardMat.SetShaderParameter("texture_opacity", textureOpacity);
		if (overlayTexture != null)
			cardMat.SetShaderParameter("overlay_texture", overlayTexture);
	}

	

	private void EnsureUniqueShaders()
	{
		if (!cardMat.ResourceLocalToScene)
		{
			cardMat = (ShaderMaterial)cardMat.Duplicate();
			cardMat.ResourceLocalToScene = true;
			cardRect.Material = cardMat;
		}

		
	}

	

	private void SetProperty<T>(ref T field, T value, Action? onChanged = null)
	{
		if (!EqualityComparer<T>.Default.Equals(field, value))
		{
			field = value;
			onChanged?.Invoke();
		}
	}
}


