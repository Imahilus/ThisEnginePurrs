using System;
using System.Reflection;

namespace Engine.UI.Elements;

public class ElementTypeDefinition
{
    public Type ElementType;
    public ConstructorInfo Constructor;


    public ElementTypeDefinition(Type elementType, ConstructorInfo constructor)
    {
        ElementType = elementType;
        Constructor = constructor;
    }
}