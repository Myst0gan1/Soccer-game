using Godot;
using System;


public partial class MainMenu : Control
{
	

    [Export] private ScrollContainer scrollContainer= default!;
    [Export] private Godot.Collections.Array<Control> menuButtons = new();

    private float scrollTarget = 0f;
    private Tween scrollTween=default!;

    public override void _Ready()
    {
        scrollTarget = scrollContainer.ScrollHorizontal;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseEvent)
        {
            if (mouseEvent.ButtonIndex == MouseButton.WheelUp)
                scrollTarget -= 20;
            else if (mouseEvent.ButtonIndex == MouseButton.WheelDown)
                scrollTarget += 20;

            scrollTarget = Mathf.Clamp(scrollTarget, 0, (float)scrollContainer.GetHScrollBar().MaxValue);

            scrollTween?.Kill();
            scrollTween = CreateTween();
            scrollTween.TweenProperty(scrollContainer, "scroll_horizontal", scrollTarget, 0.4f)
                .SetTrans(Tween.TransitionType.Sine)
                .SetEase(Tween.EaseType.Out);
        }
    }

    public override void _Process(double delta)
    {
        foreach (Control button in menuButtons)
            HandleButton(button);
    }

    private void HandleButton(Control button)
    {
		button.PivotOffset = button.Size / 2;
		
        var mousePos = GetViewport().GetMousePosition();
        bool hovered = button.GetGlobalRect().HasPoint(mousePos);
        bool pressed = Input.IsMouseButtonPressed(MouseButton.Left);

        if (hovered)
        {
            if (pressed)
                Animate(button, new Vector2(0.85f, 0.75f), 0.1f);
            else
                Animate(button, new Vector2(1.05f, 1.15f), 0.15f);
            button.ZIndex = 5;
        }
        else
        {
            Animate(button, Vector2.One, 0.15f);
            button.ZIndex = 0;
        }
    }

    private void Animate(Control node, Vector2 scale, float duration)
    {
        var tween = CreateTween();
        tween.TweenProperty(node, "scale", scale, duration)
            .SetTrans(Tween.TransitionType.Back)
            .SetEase(Tween.EaseType.Out);
    }
}


