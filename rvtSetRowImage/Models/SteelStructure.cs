using Autodesk.Revit.DB;
using System;

namespace rvtSetRowImage.Models
{
    public class SteelStructure
    {
        private readonly Guid _par_ADSK_SectionType = new Guid("c43fa9f2-df70-412d-aa0b-2c6106d5d7c0");
        private readonly Guid _par_ADSK_Name = new Guid("e6e0f5cd-3e26-485b-9342-23882b20eb43");
        private readonly Guid _par_ADSK_Material = new Guid("8b5e61a2-b091-491c-8092-0b01a55d4f44");

        public Element Element { get; set; }
        public ElementId Id { get; set; }
        public string SectionType { get; private set; }
        public string SectionName { get; private set; }
        public string Material { get; private set; }

        public SteelStructure(Element element, Element elementType)
        {
            Element = element;

            Id = element.Id;

            SectionType = GetParameterValue(_par_ADSK_SectionType, element, elementType);

            SectionName = GetParameterValue(_par_ADSK_Name, element, elementType);

            Material = GetParameterValue(_par_ADSK_Material, element, elementType);
        }

        private string GetParameterValue(Guid guid, Element element, Element elementType)
        {
            if (element?.get_Parameter(guid)?.HasValue == true)
            {
                return element.get_Parameter(guid)?.AsValueString();
            }
            else
            {
                return elementType?.get_Parameter(guid)?.AsValueString();
            }
        }
    }
}
