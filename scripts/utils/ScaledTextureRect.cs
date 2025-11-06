using Godot;

[Tool]
public partial class ScaledTextureRect : TextureRect
{
	private float relativeScale = 1.0f;

	[Export(PropertyHint.Range, "0.1,5,0.05")]
	public float RelativeScale
	{
		get => relativeScale;
		set
		{
			if (Mathf.IsEqualApprox(relativeScale, value)) return;
			relativeScale = value;
			UpdateLayout();
		}
	}

	public override void _Ready()
	{
		UpdateLayout();
	}

	private void UpdateLayout()
	{
		AnchorBottom = 1;
		AnchorLeft = 1;
		PivotOffset = new Vector2(Size.X, Size.Y);

		if (GetParent() is Control parent)
		{
			var scaleX = parent.Size.X / Size.X;
			var scaleY = parent.Size.Y / Size.Y;
			float minScale = Mathf.Min(scaleX, scaleY) * relativeScale;

			Scale = new Vector2(minScale, minScale);
		}

	}
}
