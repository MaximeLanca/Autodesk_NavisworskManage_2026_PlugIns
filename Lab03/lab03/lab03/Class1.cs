using Autodesk.Navisworks.Api;
using Autodesk.Navisworks.Api.DocumentParts;
using Autodesk.Navisworks.Api.Plugins;
using System;
using System.Text;
using System.Windows.Forms;
using NwApp = Autodesk.Navisworks.Api.Application;

namespace Lab03
{
    [Plugin("AppendAndGrids", "MAXI", DisplayName = "Lab 3 Grids", ToolTip = "Apprnd B, show grids, save NWD")]
    [AddInPlugin(AddInLocation.AddIn)]
    public class AppendAndGrids : AddInPlugin
    {
        const string FileB = "C:\\Users\\Maxime LANCA\\Desktop\\workspaceMLA\\api\\api_navisworks\\Navisworks_Training_Labs_2015_0921\\NwLabs\\B.rvt";
        const string Output = "C:\\Users\\Maxime LANCA\\Desktop\\workspaceMLA\\api\\api_navisworks\\Navisworks_Training_Labs_2015_0921\\NwLabs\\navis.nwd";

        public override int Execute(params string[] parameters)
        {
            try
            {
                Document doc = NwApp.ActiveDocument;
                if (!doc.TryAppendFile(FileB))
                {
                    MessageBox.Show("Impossible d'ajouter " + FileB);
                    return 0;
                }
                DocumentGrids grids = doc.Grids;
                grids.RenderMode = GridsRenderMode.AboveAndBelow;

                GridSystem active = grids.ActiveSystem;
                if (active == null)
                {
                    MessageBox.Show("Aucun système de grilles actif dans le modèle");
                }
                else
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("Système de grilles actif: " + active.DisplayName);
                    sb.AppendLine();
                    sb.AppendLine("Niveau :");
                    foreach (GridLevel line in active.Levels)
                    {
                        sb.AppendLine(" " + line.DisplayName);
                        MessageBox.Show(sb.ToString());
                    }
                }

                doc.SaveFile(Output);
                MessageBox.Show("Enregistré : " + Output);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            return 0;
        }

        [Plugin("LabPane", "MAXI", DisplayName = "Lab 2 Pane")]
        [DockPanePlugin(200, 300)]
        public class LabPane : DockPanePlugin
        {
            public override Control CreateControlPane()
            {
                var panel = new Panel { Dock = DockStyle.Fill };
                var btn = new Button { Text = "Lancer HelloHelp", Dock = DockStyle.Top, Height = 40 };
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
    }
}

