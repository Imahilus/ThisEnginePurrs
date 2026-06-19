using System.Collections.Generic;
using Engine.Core.Properties;
using Engine.Log;
using Engine.UI;
using Engine.UI.Elements;

namespace Engine.UIElements;

public class TableContainer: ListContainer
{
    public TableContainer(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        ListRenderDirection = ListRenderDirections.Vertical;
    }


    public TableContainer()
    {
        ListRenderDirection = ListRenderDirections.Vertical;
    }
    
    
    public override void AddChild(Element child)
    {
        if (child is Row)
        {
            base.AddChild(child);
            return;
        }
        Logger.LogStatically(Logger.Level.ERROR, "Tried to add a child to TableContainer that is not a Row.");
    }


    public override UIMLElement Duplicate()
    {
        TableContainer copy = new TableContainer
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            PropertyOverrides = PropertyOverrides,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding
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
    
    
    protected new void SetListRenderDirection(string _)
    {
    }
}


public class Row: ListContainer
{
    public Row(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        ListRenderDirection = ListRenderDirections.Horizontal;
        Width = new AbsoluteOrRelativeDimension("100%");
    }


    public Row()
    {
        ListRenderDirection = ListRenderDirections.Horizontal;
        Width = new AbsoluteOrRelativeDimension("100%");
    }


    public override void AddChild(Element child)
    {
        if(child is Column childColumn)
        {
            childColumn.Index = Children.Count;
            base.AddChild(child);
            return;
        }
        Logger.LogStatically(Logger.Level.ERROR, "Tried to add a non-Column child to a TableContainer Row.");
    }


    public override UIMLElement Duplicate()
    {
        Row copy = new Row
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            PropertyOverrides = PropertyOverrides,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding,
            HorizontalAlignment = HorizontalAlignment,
            VerticalAlignment = VerticalAlignment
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


    public override float GetOuterWidth()
    {
        if(Parent is TableContainer)
        {
            return Parent.GetInnerWidth(this);
        }
        return 0;
    }

    
    private bool _heightRecursionPrevention = false;
    public override float GetOuterHeight()
    {
        if(Height != null)
        {
            return base.GetOuterHeight();
        }
        if(!_heightRecursionPrevention && Parent is TableContainer)
        {
            float parentInnerHeight = Parent.GetInnerHeight(this);
            float maxColumnHeight = 0;
            foreach(Element child in Children)
            {
                if(child is Column column)
                {
                    _heightRecursionPrevention = true;
                    maxColumnHeight = float.Min(parentInnerHeight, float.Max(maxColumnHeight, column.GetOuterHeight()));
                    _heightRecursionPrevention = false;
                }
            }
            return float.Max(parentInnerHeight, maxColumnHeight);
        }
        return 0;
    }


    protected new void SetListRenderDirection(string _)
    {
    }
}


public class Column: Container
{
    public int Index = -1;
    
    
    public Column(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
        Height = new AbsoluteOrRelativeDimension("100%");
    }


    public Column()
    {
        Height = new AbsoluteOrRelativeDimension("100%");
    }


    public override UIMLElement Duplicate()
    {
        Column copy = new Column
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            PropertyOverrides = PropertyOverrides,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding,
            HorizontalAlignment = HorizontalAlignment,
            VerticalAlignment = VerticalAlignment,
            
            Index = Index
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


    public override float GetOuterWidth()
    {
        if(Index >= 0 && Parent is Row && Parent.Parent is TableContainer tableContainer)
        {
            float maxWidth = 0;
            foreach(Element tableContainerChild in tableContainer.Children)
            {
                if(tableContainerChild is Row row)
                {
                    if(row.Children.Count > Index && row.Children[Index] is Column column)
                    {
                        maxWidth = float.Max(maxWidth, column.GetOuterWidthWithoutCheckingOtherColumns());
                    }
                }
            }
            return maxWidth;
        }
        return 0;
    }
    
    
    public float GetOuterWidthWithoutCheckingOtherColumns()
    {
        return base.GetOuterWidth();
    }

    
    private bool _heightRecursionPrevention = false;
    public override float GetOuterHeight()
    {
        if(Height != null)
        {
            return base.GetOuterHeight();
        }
        if(!_heightRecursionPrevention && Parent is Row)
        {
            float parentInnerHeight = Parent.GetInnerHeight(this);
            float maxColumnHeight = 0;
            foreach(Element child in Children)
            {
                _heightRecursionPrevention = true;
                maxColumnHeight = float.Min(parentInnerHeight, float.Max(maxColumnHeight, child.GetOuterHeight()));
                _heightRecursionPrevention = false;
            }
            return float.Max(parentInnerHeight, maxColumnHeight);
        }
        return 0;
    }
}