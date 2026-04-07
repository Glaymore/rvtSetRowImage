using Autodesk.Revit.UI;
using System;
using System.Linq;
using System.Reflection;

namespace rvtSetRowImage
{
    internal class rvtSetRowImageApp : IExternalApplication
    {
        private const string TabName = "Dogma_КР";
        private const string PanelName = "Тестирование";

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string assemblyName = Assembly.GetExecutingAssembly().Location;
                try
                {
                    application.CreateRibbonTab(TabName);
                }
                catch { }

                RibbonPanel ribbonPanel = application.GetRibbonPanels(TabName).FirstOrDefault(p => p.Name == PanelName);

                if (ribbonPanel == null)
                {
                    ribbonPanel = application.CreateRibbonPanel(TabName, PanelName);
                }

                PushButtonData buttonData = new PushButtonData(name: "rvtSetRowImage", text: $"Высота{Environment.NewLine}строки ТСМ", assemblyName: assemblyName, className: "rvtSetRowImage.Command");

                PushButton pushButton = ribbonPanel.AddItem(buttonData) as PushButton;

                //pushButton.Image = new BitmapImage(new Uri(@"pack://application:,,,/rvtSetRowImage;component/Icons/Icon_16.ico"));
                //pushButton.LargeImage = new BitmapImage(new Uri(@"pack://application:,,,/rvtSetRowImage;component/Icons/Icon_32.ico"));
                //pushButton.ToolTip = "";

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtSetRowImage", ex.StackTrace);
                return Result.Failed;
            }
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Error: rvtSetRowImage", ex.StackTrace);
                return Result.Failed;
            }
        }
    }
}
