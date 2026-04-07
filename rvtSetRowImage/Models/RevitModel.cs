using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using rvtSetRowImage.Views;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace rvtSetRowImage.Models
{
    public class RevitModel
    {
        private UIDocument uidoc = null;
        private Document doc = null;

        private string _commandName;

        private const string _imageLibraryPath = "P:\\0000_BIM\\06_Библиотека\\02_КР\\!Высота_строки";

        private const string _par_TypeImage_Name = "dogma_Высота строки_СМП_ГОСТ";
        private const string _par_SectionImage_Name = "dogma_Высота строки_СМП_Сечение";

        private Guid _par_ADSK_SSElementType = new Guid("e44ced8e-6502-4492-90ed-a9277be479db");


        public RevitModel(UIApplication uiapp, string commandName)
        {
            uidoc = uiapp.ActiveUIDocument;
            doc = uidoc.Document;

            _commandName = commandName;
        }


        public bool CheckLibraryPath()
        {
            if (Directory.Exists(_imageLibraryPath))
            {
                return true;
            }

            new MessageWindow(_commandName, $"Путь к библиотеке не найден!\n{_imageLibraryPath}\n\nПроверьте подключение к диску или обратитесь к BIM-координатору!").ShowDialog();

            return false;
        }


        public ViewSchedule GetTargetSchedule()
        {
            var selectedElementIds = uidoc.Selection.GetElementIds();

            if (doc.ActiveView is ViewSchedule)
            {
                ViewSchedule schedule = doc.ActiveView as ViewSchedule;

                if (IsTargetViewSchedule(schedule))
                {
                    return schedule;
                }
            }
            else if (selectedElementIds.Count > 0)
            {
                foreach (ElementId selectedElementId in selectedElementIds)
                {
                    Element element = doc.GetElement(selectedElementId);

                    if (element is ScheduleSheetInstance)
                    {
                        ViewSchedule schedule = doc.GetElement((element as ScheduleSheetInstance).ScheduleId) as ViewSchedule;

                        if (IsTargetViewSchedule(schedule))
                        {
                            return schedule;
                        }
                    }
                    else if (element is ViewSchedule)
                    {
                        ViewSchedule schedule = element as ViewSchedule;

                        if (IsTargetViewSchedule(schedule))
                        {
                            return schedule;
                        }
                    }
                }
            }

            new MessageWindow(_commandName, "Выберите техническую спецификацию металлопроката!").ShowDialog();

            if (doc.ActiveView is ViewSheet)
            {
                try
                {
                    Reference pickElement = uidoc.Selection.PickObject(ObjectType.Element, new ScheduleSheetInstanceFilter(), "Выбор спецификации металлопроката:");

                    if (pickElement != null)
                    {
                        Element element = doc.GetElement(pickElement.ElementId);

                        ViewSchedule schedule = doc.GetElement((element as ScheduleSheetInstance).ScheduleId) as ViewSchedule;

                        if (IsTargetViewSchedule(schedule))
                        {
                            return schedule;
                        }

                        new MessageWindow(_commandName, "Выбранная спецификация не является технической спецификацией металлопроката!").ShowDialog();
                    }
                }
                catch { }
            }

            return null;
        }


        private bool IsTargetViewSchedule(ViewSchedule schedule)
        {
            string fieldName = schedule.Definition.GetField(0).GetName();

            if (fieldName.StartsWith("10_КМ_Метал"))
            {
                return true;
            }
            return false;
        }


        class ScheduleSheetInstanceFilter : ISelectionFilter
        {
            public bool AllowElement(Element e)
            {
                return e is ScheduleSheetInstance;
            }
            public bool AllowReference(Reference r, XYZ p)
            {
                return false;
            }
        }


        public List<SteelStructure> GetElements(ViewSchedule schedule)
        {
            List<SteelStructure> steelStructures = new List<SteelStructure>();

            List<Element> elements =
                new FilteredElementCollector(doc, schedule.Id)
                .WhereElementIsNotElementType()
                .Where(e => !e.Category.BuiltInCategory.Equals(BuiltInCategory.OST_Rebar))
                .ToList();

            foreach (Element element in elements)
            {
                Element elementType = doc.GetElement(element.GetTypeId());

                if (element?.get_Parameter(_par_ADSK_SSElementType)?.HasValue == true || elementType?.get_Parameter(_par_ADSK_SSElementType)?.HasValue == true)
                {
                    steelStructures.Add(new SteelStructure(element, elementType));
                }
            }

            return steelStructures;
        }


        public void SetRowImage(List<SteelStructure> steelStructures)
        {
            List<int> missingHeights = new List<int>();

            List<Element> rasterImages = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_RasterImages).ToList();

            Dictionary<int, ImageType> processedImages = new Dictionary<int, ImageType>();

            using (Transaction transaction = new Transaction(doc))
            {
                transaction.Start("SetRowImage");

                var groupBySectionType = steelStructures.Where(s => s.SectionType != null).GroupBy(s => s.SectionType);
                foreach (var sectionType in groupBySectionType)
                {
                    var groupByMaterial = sectionType.GroupBy(s => s.Material);
                    foreach (var material in groupByMaterial)
                    {
                        var groupBySectionName = material.GroupBy(s => s.SectionName);
                        foreach (var sectionName in groupBySectionName)
                        {
                            int sectionCount = groupBySectionName.Count();

                            if (sectionType.Key.StartsWith("Двутавры"))
                            {
                                if (sectionCount == 1)
                                {
                                    SetImage(sectionName.ToList(), 20, _par_SectionImage_Name, rasterImages, processedImages, missingHeights);
                                    SetImage(sectionName.ToList(), 20, _par_TypeImage_Name, rasterImages, processedImages, missingHeights);
                                }
                                else if (sectionCount == 2)
                                {
                                    SetImage(sectionName.ToList(), 10, _par_SectionImage_Name, rasterImages, processedImages, missingHeights);
                                    SetImage(sectionName.ToList(), 20, _par_TypeImage_Name, rasterImages, processedImages, missingHeights);
                                }
                                else
                                {
                                    SetImage(sectionName.ToList(), 8, _par_SectionImage_Name, rasterImages, processedImages, missingHeights);
                                    SetImage(sectionName.ToList(), 8 * sectionCount, _par_TypeImage_Name, rasterImages, processedImages, missingHeights);
                                }

                            }
                            else
                            {
                                SetImage(sectionName.ToList(), groupBySectionName.Count() > 1 ? 8 : 16, _par_SectionImage_Name, rasterImages, processedImages, missingHeights);
                                SetImage(sectionName.ToList(), groupBySectionName.Count() > 1 ? 8 * groupBySectionName.Count() : 16, _par_TypeImage_Name, rasterImages, processedImages, missingHeights);
                            }
                        }
                    }
                }
                transaction.Commit();
            }

            if (missingHeights.Count > 0)
            {
                missingHeights.OrderBy(h => h);

                new MessageWindow(_commandName, $"Не удалось найти изображения:\n{string.Join("\n", missingHeights.Select(h => $"{h}мм.png"))}\n\nОбратитесь к BIM-координатору!").ShowDialog();
            }
        }


        private void SetImage(List<SteelStructure> steelStructures, int height, string parameterName, List<Element> rasterImages, Dictionary<int, ImageType> processedImages, List<int> missingHeights)
        {
            if (!processedImages.TryGetValue(height, out ImageType targetImage))
            {
                string imagePath = Path.Combine(_imageLibraryPath, height + "мм.png");

                if (!File.Exists(imagePath))
                {
                    missingHeights.Add(height);
                    return;
                }

                targetImage = rasterImages.FirstOrDefault(x => x.Name == height + "мм.png") as ImageType;

                if (targetImage != null)
                {
                    if (targetImage.Source != ImageTypeSource.Link || targetImage.Path != imagePath)
                    {
                        targetImage.ReloadFrom(new ImageTypeOptions(imagePath, false, ImageTypeSource.Link));
                    }
                }
                else
                {
                    targetImage = ImageType.Create(doc, new ImageTypeOptions(imagePath, false, ImageTypeSource.Link));
                }

                processedImages[height] = targetImage;
            }

            foreach (SteelStructure steelStructure in steelStructures)
            {
                steelStructure.Element?.LookupParameter(parameterName).Set(targetImage.Id);
            }
        }
    }
}

