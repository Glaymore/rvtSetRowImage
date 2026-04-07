using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using rvtSetRowImage.Models;
using rvtSetRowImage.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace rvtSetRowImage
{
    [Transaction(TransactionMode.Manual)]
    [Regeneration(RegenerationOption.Manual)]

    public class Command : IExternalCommand
    {
        internal static UIApplication uiapp;
        internal static UIDocument uidoc;
        internal static Document doc;

        const string commandName = "Высота строки ТСМ";

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            uiapp = commandData.Application;
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            try
            {
                RevitModel revitModel = new RevitModel(uiapp, commandName);

                if (revitModel.CheckLibraryPath())
                {
                    ViewSchedule schedule = revitModel.GetTargetSchedule();

                    if (schedule != null)
                    {
                        List<SteelStructure> steelStructures = revitModel.GetElements(schedule);

                        if (steelStructures.Any())
                        {
                            revitModel.SetRowImage(steelStructures);

                            return Result.Succeeded;
                        }
                    }
                }

                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                new MessageWindow(commandName, ex.Message + "\n\n" + ex.StackTrace).ShowDialog();
                return Result.Cancelled;
            }
        }
    }
}
