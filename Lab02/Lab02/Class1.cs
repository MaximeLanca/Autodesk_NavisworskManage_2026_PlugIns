using System.Windows.Forms;
using Autodesk.Navisworks.Api.Plugins;
using NwApp = Autodesk.Navisworks.Api.Application; // éviter le conflit avex System.Windows.Forms.Application

[Plugin("HelloHelp", "MAXI", DisplayName = "Hello Help", ToolTip = "Lab 2")]
[AddInPlugin(AddInLocation.AddIn)]
public class HelloHelp : AddInPlugin
{
    public override int Execute(params string[] parameters)
    {
        MessageBox.Show("Hello World");
        return 0;
    }
}

[Plugin("LabPane", "MAXI", DisplayName = "Lab 2 Pane")]
[DockPanePlugin(200, 300)]
public class LabPane : DockPanePlugin
{
    public override Control CreateControlPane()
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        var btn = new Button { Text = "Lancer HelloHelp", Dock = DockStyle.Top ,Height=40 };
        btn.Click += (s, e) => NwApp.Plugins.ExecuteAddInPlugin("HelloHelp.MAXI");
        panel.Controls.Add(btn);
        panel.CreateControl();
        return panel;
    }

    public override void DestroyControlPane(Control pane)
    {
        pane.Dispose();
    }
}