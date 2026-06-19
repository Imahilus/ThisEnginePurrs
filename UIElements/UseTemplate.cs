using System.Collections.Generic;
using System.Linq;
using Engine.Core.Properties;
using Engine.Log;
using Engine.UI;
using Engine.UI.Elements;

namespace Engine.UIElements;

/**
 * This element is defined as an element, but doesn't truly behave like one.
 * When being duplicated from a template, it will replace itself with the template with that name.
 */
public class UseTemplate: UIMLElement
{
    private enum ElementProperties
    {
        Name, PlaceChildUnderElementWithId
    }
    
    
    private string _templateName;
    private string _elementIdForChild;
    
    
    public UseTemplate(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }


    public UseTemplate()
    {
    }


    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.Name.ToString(), true, "The 'Name' has to be the name of another template defined in any uiml file within the project.", value => !string.IsNullOrEmpty(value), SetTemplateName, GetTemplateName),
            new Property(ElementProperties.PlaceChildUnderElementWithId.ToString(), false, "The 'PlaceChildUnderElementWithId' property needs to contain the id of an element within the referenced template.", value => !string.IsNullOrEmpty(value), SetElementIdForChild, GetElementIdForChild),
        ]);
        return propertyDefinitions;
    }


    public override UIMLElement Duplicate()
    {
        if(string.IsNullOrEmpty(_templateName))
        {
            Logger.LogStatically(Logger.Level.ERROR, "Template element was used without a Name value.");
            return null;
        }
        UIMLElement templateCopy = UIManager.GetTemplate(_templateName);
        if(templateCopy == null)
        {
            Logger.LogStatically(Logger.Level.ERROR, "Template element with Name '" + _templateName + "' couldn't be duplicated as no template with that name exists.");
            return null;
        }
        templateCopy.Parent = Parent;
        templateCopy.SetElementId(Id);
        templateCopy.SetPropertyOverrides(PropertyOverrides, false);
        if(!string.IsNullOrEmpty(StylesheetClass))
        {
            templateCopy.SetStylesheetClass(StylesheetClass);
        }
        templateCopy.ApplyProperties();
        if(Children.Count > 0)
        {
            UIMLElement firstChild =  Children.First(child => child is UIMLElement) as UIMLElement;
            if(!string.IsNullOrEmpty(_elementIdForChild))
            {
                UIMLElement referencedIdUIMLElement = templateCopy.GetElementWithId(_elementIdForChild);
                if(referencedIdUIMLElement != null && firstChild != null)
                {
                    referencedIdUIMLElement.AddChild(firstChild.Duplicate());
                }
            }
            else if(firstChild != null)
            {
                templateCopy.AddChild(firstChild.Duplicate());
            }
        }
        return templateCopy;
    }
    
    
    public void SetTemplateName(string templateName)
    {
        _templateName = templateName;
    }
    
    
    public string GetTemplateName()
    {
        return _templateName;
    }
    
    
    public void SetElementIdForChild(string elementId)
    {
        _elementIdForChild = elementId;
    }
    
    
    public string GetElementIdForChild()
    {
        return _elementIdForChild;
    }
}