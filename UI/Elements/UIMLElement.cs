using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Engine.Core.Properties;

namespace Engine.UI.Elements;


public class UIMLElement : Element
{
    protected string StylesheetClass = "";
    protected string Id = null;
    protected Dictionary<string, string> PropertyOverrides;
    
    
    /**
     * <Summary>
     * Base UI Element class. Should be inherited to provide any real functionality.
     * Note that any inheriting class should have the following methods:
     * Constructor with the following parameters:
     *     UIManager
     *     string elementClass the stylesheet class for this element; can be an empty string for none - in which case styling for a parent element is used
     *     Element parent the parent element
     *     Dictionary<string, string> with property overrides; null means no overrides
     *     string The value to pass to the element. How this is used depends on the Element
     * Constructor without any parameters
     * Duplicate method without any parameters that returns Element
     * Optionally override GetPropertyDefinitions to define additional properties for the inheriting class.
     * </Summary>
     */
    public UIMLElement(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager)
    {
        UIManager = uiManager;
        StylesheetClass = elementClass;
        Parent = parent;
        PropertyOverrides = propertyOverrides;

        Dictionary<string,string> propertyValues = UIManager.GetPropertiesForElement(this).ToDictionary();
        if(PropertyOverrides != null)
        {
            foreach(KeyValuePair<string, string> property in PropertyOverrides)
            {
                propertyValues[property.Key] = property.Value;
            }
        }
        
        List<Property> propertyErrors = CheckProperties(propertyValues);
        if (propertyErrors.Count > 0)
        {
            throw new PropertyErrorException(propertyErrors, propertyValues);
        }
        ApplyProperties();
    }


    public UIMLElement() : base(null)
    {
    }
    
    
    public virtual UIMLElement Duplicate()
    {
        UIMLElement copy = new UIMLElement
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height
        };
        Children.ForEach(child =>
        {
            if (child is UIMLElement uimlChild)
            {
                UIMLElement childCopy = uimlChild.Duplicate();
                childCopy.Parent = copy;
                copy.Children.Add(childCopy);
            }
        });
        
        return copy;
    }
    
    
    /**
     * <Summary>
     * Retrieve the first child node that has the id provided.
     * Returns null if not found.
     * </Summary>
     */
    public UIMLElement GetElementWithId(string id)
    {
        if(Id == id)
        {
            return this;
        }
        foreach(Element child in Children)
        {
            if(child is UIMLElement uimlChild)
            {
                UIMLElement requestedUIMLElement = uimlChild.GetElementWithId(id);
                if(requestedUIMLElement != null)
                {
                    return requestedUIMLElement;
                }
            }
        }
        return null;
    }
    
    
    /*
     * <Summary>
     * Used to find the node in a template
     * </Summary>
     */
    public void SetElementId(string id)
    {
        Id = id;
    }
    
    
    public void SetPropertyOverrides(Dictionary<string, string> newPropertyOverrides, bool immediatelyApplyNewOverrides = true)
    {
        PropertyOverrides = newPropertyOverrides;
        if(immediatelyApplyNewOverrides)
        {
            SetStylesheetClass(StylesheetClass);
        }
    }
    

    public void SetStylesheetClass(string className)
    {
        StylesheetClass = className;
        ApplyProperties();
    }


    public string GetStylesheetClass()
    {
        return string.IsNullOrEmpty(StylesheetClass) ? "" : StylesheetClass;
    }

    
    private List<Property> CheckProperties(Dictionary<string, string> suppliedProperties)
    {
        List<Property> propertyErrors = [];

        foreach (Property property in GetPropertyDefinitions())
        {
            if (property.Required)
            {
                if (suppliedProperties.ContainsKey(property.Name))
                {
                    if (!property.PropertyCanBeAssignedFromThisValue(suppliedProperties[property.Name]))
                    {
                        propertyErrors.Add(property);
                    }   
                }
                else
                {
                    propertyErrors.Add(property);
                }
            }
            else
            {
                if (suppliedProperties.ContainsKey(property.Name))
                {
                    if (!property.PropertyCanBeAssignedFromThisValue(suppliedProperties[property.Name]))
                    {
                        propertyErrors.Add(property);
                    }   
                }
            }
        }
        
        return propertyErrors;
    }
    
    
    public void ApplyProperties()
    {
        Dictionary<string,string> propertyValues = UIManager.GetPropertiesForElement(this).ToDictionary();
        if (PropertyOverrides != null)
        {
            foreach (KeyValuePair<string, string> property in PropertyOverrides)
            {
                propertyValues[property.Key] = property.Value;
            }
        }

        foreach (Property property in GetPropertyDefinitions())
        {
            if (propertyValues.ContainsKey(property.Name))
            {
                property.SetValue(propertyValues[property.Name]);
            }
        }

        foreach (Element child in Children)
        {
            if(child is UIMLElement uimlChild)
            {
                uimlChild.ApplyProperties();
            }
        }
    }


    public class PropertyErrorException: Exception
    {
        public PropertyErrorException(List<Property> propertyErrors, Dictionary<string, string> properties): 
            base(ErrorsToMessages(propertyErrors, properties))
        {
        }
        
        private static string ErrorsToMessages(List<Property> propertyErrors, Dictionary<string, string> suppliedProperties)
        {
            StringBuilder sb = new StringBuilder();
            foreach (Property property in propertyErrors)
            {
                string error = property.ErrorMessage;
                string suppliedValue = suppliedProperties.ContainsKey(property.Name) ? suppliedProperties[property.Name] : "No value supplied";
                sb.AppendLine("    " + error + "; Value was '" + suppliedValue + "'");
            }

            return sb.ToString();
        }
    }
}