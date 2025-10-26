using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace Task1_1
{
    [Transaction(TransactionMode.Manual)]
    public class SelectionTool : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            //Selection of elements
            try
            {
                IList<Reference> pickedRefs = uiDoc.Selection.PickObjects(ObjectType.Element, new FamilyInstanceFilter(), "Выберите элементы");
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            foreach (var pickedRef in pickedRefs)
            {

                Element element = doc.GetElement(pickedRef);
                Category cat = element.Category;
                string categoryName = cat.Name;
                if (dictionary.ContainsKey(categoryName))
                {
                    dictionary[categoryName]++;
                }
                else
                {
                    dictionary.Add(categoryName, 1);
                }
            }

            TaskDialog.Show("Инфо", string.Join(", ", dictionary));
            }
            catch
            {
                TaskDialog.Show("Инфо", $"Элементы не выбраны");
            }
            return Result.Succeeded;
        }
    }
}