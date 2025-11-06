using Godot;
using System;
using System.Collections.Generic;
namespace utils;

[Tool]
public partial class ChamferedRect : Control
{
	private ColorRect cardRect = null!;
	private ColorRect shadowRect = null!;
	private ShaderMaterial cardMat = null!;
	private ShaderMaterial shadowMat = null!;

	// Card properties
	private Vector2 bounds = new(500, 500);
	private float cutSize = 20f;
	private float smoothness = 2f;
	private float angle = 0.7854f;
	private Texture2D? overlayTexture;
	private float textureOpacity = 0.5f;
	private Color cardColor = Colors.White;

	// Shadow properties
	private bool enableShadow = false;
	private bool enablePanel = false;
	private Color shadowColor = new(0, 0, 0, 0.5f);
	private float shadowDistance = 5f;
	private float shadowAngle = 45f;
	private float shadowBlur = 8f;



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

	[ExportGroup("Shadow")]
	[Export]
	public bool EnableShadow
	{
		get => enableShadow;
		set => SetProperty(ref enableShadow, value, UpdateShaders);
	}

	[Export]
	public Color ShadowColor
	{
		get => shadowColor;
		set => SetProperty(ref shadowColor, value, UpdateShaders);
	}

	[Export(PropertyHint.Range, "0,100,0.1")]
	public float ShadowDistance
	{
		get => shadowDistance;
		set => SetProperty(ref shadowDistance, Mathf.Max(0f, value), UpdateShaders);
	}

	[Export(PropertyHint.Range, "0,360,1")]
	public float ShadowAngle
	{
		get => shadowAngle;
		set => SetProperty(ref shadowAngle, value, UpdateShaders);
	}

	[Export(PropertyHint.Range, "0,1000,0.1")]
	public float ShadowBlur
	{
		get => shadowBlur;
		set => SetProperty(ref shadowBlur, Mathf.Max(0f, value), UpdateShaders);
	}


	private Panel _panel=null!;

    

    public void SetPanelEnabled(bool enabled)
    {
        _panel.Visible = enabled;
    }

	public override void _Ready()
	{
		InitializeNodes();
		EnsureUniqueShaders();
		UpdateShaders();
		_panel = GetNode<Panel>("Panel");
	}

	public override void _Notification(int what)
	{
		if (what == NotificationResized && cardMat != null && shadowMat != null)
		{
			cardMat.SetShaderParameter("rect_size", Size);
			shadowMat.SetShaderParameter("rect_size", Size);
			UpdateShadowRectPosition();
		}
	}

	private void InitializeNodes()
	{
		cardRect = GetNode<ColorRect>("Card");
		shadowRect = GetNode<ColorRect>("Shadow");

		if (cardRect.Material is not ShaderMaterial cMat)
			throw new InvalidOperationException("Card must have a ShaderMaterial");
		if (shadowRect.Material is not ShaderMaterial sMat)
			throw new InvalidOperationException("Shadow must have a ShaderMaterial");

		cardMat = cMat;
		shadowMat = sMat;
	}

	private void UpdateShaders()
	{
		if (!IsInsideTree()) return;

		if (cardRect == null || shadowRect == null)
		{
			InitializeNodes();
			EnsureUniqueShaders();
		}

		CustomMinimumSize = bounds;
		cardRect!.CustomMinimumSize = bounds;
		shadowRect!.CustomMinimumSize = bounds;

		SetCardShaderParameters();
		SetShadowShaderParameters();

		shadowRect.Visible = enableShadow;
		UpdateShadowRectPosition();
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

	private void SetShadowShaderParameters()
	{
		shadowMat.SetShaderParameter("cut_size", cutSize);
		shadowMat.SetShaderParameter("chamfer_smoothness", smoothness);
		shadowMat.SetShaderParameter("bg_color", shadowColor);
		shadowMat.SetShaderParameter("bevel_angle", angle);
		shadowMat.SetShaderParameter("rect_size", Size);
		shadowMat.SetShaderParameter("shadow_blur", shadowBlur);
		shadowMat.SetShaderParameter("is_shadow", true);
	}

	private void EnsureUniqueShaders()
	{
		if (!cardMat.ResourceLocalToScene)
		{
			cardMat = (ShaderMaterial)cardMat.Duplicate();
			cardMat.ResourceLocalToScene = true;
			cardRect.Material = cardMat;
		}

		if (!shadowMat.ResourceLocalToScene)
		{
			shadowMat = (ShaderMaterial)shadowMat.Duplicate();
			shadowMat.ResourceLocalToScene = true;
			shadowRect.Material = shadowMat;
		}
	}

	private void UpdateShadowRectPosition()
	{
		float rad = Mathf.DegToRad(shadowAngle + 90f);
		shadowRect.Position = new(-Mathf.Cos(rad) * shadowDistance, Mathf.Sin(rad) * shadowDistance);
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
