using Godot;
using System;
using System.Collections.Generic;

public partial class Lineup : Control
{
    [Export] private Control fvContainer;
    [Export] private Control svContainer;
    [Export] private Control tvContainer;
    [Export] private Control ftvContainer;
    [Export] private Control fthvContainer;

    
    private class PanelControlPair
    {
        public Panel panel;
        public Control ctrl;

        public PanelControlPair(Panel p, Control c)
        {
            panel = p;
            ctrl = c;
        }
    }

    
    private List<PanelControlPair> groups = new List<PanelControlPair>();

    public override void _Ready()
    {
        
        CollectPairs(fvContainer);
        CollectPairs(svContainer);
        CollectPairs(tvContainer);
        CollectPairs(ftvContainer);
        CollectPairs(fthvContainer);

        
        HideAll();
    }

    public override void _Process(double delta)
    {
        
        Vector2 mousePos = GetViewport().GetMousePosition();

        bool hoveredSomething = false;

        
        foreach (PanelControlPair pair in groups)
        {
            
            if (pair.panel.GetGlobalRect().HasPoint(mousePos))
            {
                ShowOnly(pair.ctrl); 
                hoveredSomething = true;
                break; 
            }
        }

        
        if (!hoveredSomething)
        {
            HideAll();
        }
    }

	
	private void CollectPairs(Control container)
    {
        foreach (Node child in container.GetChildren())
        {
            if (child is VBoxContainer vbox)
            {
                Panel foundPanel = null;
                Control foundControl = null;

                foreach (Node grandchild in vbox.GetChildren())
                {
                    if (grandchild is Panel panelNode)
                        foundPanel = panelNode;
                    else if (grandchild is Control controlNode)
                        foundControl = controlNode;
                }

                if (foundPanel != null && foundControl != null)
                {
                    groups.Add(new PanelControlPair(foundPanel, foundControl));
                }

                CollectPairs(vbox);
            }
        }
    }

	private void ShowOnly(Control target)
	{
		foreach (PanelControlPair pair in groups)
		{
			pair.ctrl.Visible = (pair.ctrl == target);
		}
	}

    private void HideAll()
    {
        foreach (PanelControlPair pair in groups)
        {
            pair.ctrl.Visible = false;
        }
    }
}
