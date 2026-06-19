using System.Collections.Generic;
using System.Linq;

namespace Engine.UI.Elements;

public class StyleSheetProperties
{
    public string ElementName;
    public string ElementClass;
    public Dictionary<string, string> Properties = new();
    public List<StyleSheetProperties> ChildElements = new();

    public StyleSheetProperties(string elementName, string elementClass)
    {
        ElementName = elementName;
        ElementClass = elementClass;
    }

    public List<string> GetUsedClasses()
    {
        List<string> usedClasses = [];
        if (ElementClass != null)
        {
            usedClasses.Add(ElementClass);
        }

        ChildElements.ForEach(child => usedClasses.AddRange(child.GetUsedClasses()));
        return usedClasses;
    }


    public bool HasProperty(string propertyName)
    {
        return Properties.ContainsKey(propertyName);
    }


    public string GetProperty(string propertyName)
    {
        return Properties[propertyName];
    }


    public override string ToString()
    {
        return "[" + ElementName + ": " + ElementClass + ", Properties {" + Properties + "}, hasChildren: " + ChildElements.Any() + "]";
    }
}