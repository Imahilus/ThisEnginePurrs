using System.Collections.Generic;
using Engine.Camera;
using Engine.Core.Properties;
using Engine.UI;
using Engine.UI.Elements;
using Microsoft.Xna.Framework;

namespace Engine.UIElements;

public class NinePatch : Texture 
{
    private enum ElementProperties
    {
        PatchX, PatchY, PatchWidth, PatchHeight,
        LeftCut, RightCut, TopCut, BottomCut,
        ThreePartHorizontalBars, ThreePartVerticalBars,
        BarLeftCut, BarRightCut, BarTopCut, BarBottomCut,
    }


    public int PatchX;
    public int PatchY;
    public int PatchWidth;
    public int PatchHeight;
    public int LeftCut;
    public int RightCut;
    public int TopCut;
    public int BottomCut;
    public bool ThreePartHorizontalBars = false;
    public int BarLeftCut = 0;
    public int BarRightCut = 0;
    public bool ThreePartVerticalBars = false;
    public int BarTopCut = 0;
    public int BarBottomCut = 0;
    
    
    public NinePatch(UIManager uiManager, string elementClass, UIMLElement parent, Dictionary<string, string> propertyOverrides, string value) : base(uiManager, elementClass, parent, propertyOverrides, value)
    {
    }
    

    public NinePatch()
    {
    }
    

    public override List<Property> GetPropertyDefinitions()
    {
        List<Property> propertyDefinitions = base.GetPropertyDefinitions();
        propertyDefinitions.AddRange([
            new Property(ElementProperties.PatchWidth.ToString(), true, "The '" + ElementProperties.PatchWidth + "' property should contain a positive integer value.", IsValidDimensionValue, SetPatchWidth, GetPatchWidth),
            new Property(ElementProperties.PatchHeight.ToString(), true, "The '" + ElementProperties.PatchHeight + "' property should contain a positive integer value.", IsValidDimensionValue, SetPatchHeight, GetPatchHeight),
            new Property(ElementProperties.PatchX.ToString(), false, "The '" + ElementProperties.PatchX + "' property should contain a positive integer value.", IsValidDimensionValue, SetPatchX, GetPatchX),
            new Property(ElementProperties.PatchY.ToString(), false, "The '" + ElementProperties.PatchY + "' property should contain a positive integer value.", IsValidDimensionValue, SetPatchY, GetPatchY),
            new Property(ElementProperties.LeftCut.ToString(), true, "The '" + ElementProperties.LeftCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetLeftCut, GetLeftCut),
            new Property(ElementProperties.RightCut.ToString(), true, "The '" + ElementProperties.RightCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetRightCut, GetRightCut),
            new Property(ElementProperties.TopCut.ToString(), true, "The '" + ElementProperties.TopCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetTopCut, GetTopCut),
            new Property(ElementProperties.BottomCut.ToString(), true, "The '" + ElementProperties.BottomCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetBottomCut, GetBottomCut),
            new Property(ElementProperties.ThreePartHorizontalBars.ToString(), false, "The '" + ElementProperties.ThreePartHorizontalBars + "' property should contain 'True' or 'False'.", value => bool.TryParse(value, out _), SetThreePartHorizontalBars, GetThreePartHorizontalBars),
            new Property(ElementProperties.BarLeftCut.ToString(), false, "The '" + ElementProperties.BarLeftCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetBarLeftCut, GetBarLeftCut),
            new Property(ElementProperties.BarRightCut.ToString(), false, "The '" + ElementProperties.BarRightCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetBarRightCut, GetBarRightCut),
            new Property(ElementProperties.ThreePartVerticalBars.ToString(), false, "The '" + ElementProperties.ThreePartVerticalBars + "' property should contain 'True' or 'False'.", value => bool.TryParse(value, out _), SetThreePartVerticalBars, GetThreePartVerticalBars),
            new Property(ElementProperties.BarTopCut.ToString(), false, "The '" + ElementProperties.BarTopCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetBarTopCut, GetBarTopCut),
            new Property(ElementProperties.BarBottomCut.ToString(), false, "The '" + ElementProperties.BarBottomCut + "' property should contain a positive integer value.", IsValidDimensionValue, SetBarBottomCut, GetBarBottomCut),

        ]);
        return propertyDefinitions;
    }

    public override UIMLElement Duplicate()
    {
        UIMLElement copy = new NinePatch()
        {
            Id = Id,
            UIManager = UIManager,
            StylesheetClass = StylesheetClass,
            PropertyOverrides = PropertyOverrides,
            TexturePath = TexturePath,
            CapturesMouse = CapturesMouse,
            Position = Position,
            Visible = Visible,
            Width = Width,
            Height = Height,
            Padding = Padding,
            
            PatchWidth = PatchWidth,
            PatchHeight = PatchHeight,
            PatchX = PatchX,
            PatchY = PatchY,
            LeftCut = LeftCut,
            RightCut = RightCut,
            TopCut = TopCut,
            BottomCut = BottomCut,
            ThreePartHorizontalBars = ThreePartHorizontalBars,
            BarLeftCut = BarLeftCut,
            BarRightCut = BarRightCut,
            ThreePartVerticalBars = ThreePartVerticalBars,
            BarTopCut = BarTopCut,
            BarBottomCut = BarBottomCut,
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
    
    
    public override void Draw(Camera2D camera, Vector2 globalParentPosition)
    {
        if(Visible)
        {
            OnDraw(camera, globalParentPosition);
            Vector2 globalPosition = globalParentPosition + Position;
            globalPosition.X += LeftCut + Padding.X;
            globalPosition.Y += TopCut + Padding.Y;
            for(int i = Children.Count - 1; i >= 0; i--)
            {
                Children[i].Draw(camera, globalPosition);
            }
        }
    }

    
    public override void OnDraw(Camera2D camera, Vector2 globalParentPosition)
    {
        int renderWidth = (int) GetOuterWidth();
        int renderHeight = (int) GetOuterHeight();
        if (renderWidth >= PatchWidth && renderHeight >= TopCut + (PatchHeight - BottomCut))
        {
            DrawCenter(camera, renderWidth, renderHeight, globalParentPosition);
            DrawCorners(camera, renderWidth, renderHeight, globalParentPosition);
            DrawBars(camera, renderWidth, renderHeight, globalParentPosition);
        }
    }


    public override float GetInnerWidth(Element uimlElementAsking)
    {
        return GetOuterWidth() - LeftCut - (PatchWidth - RightCut) - Padding.X - Padding.Z;
    }

    
    public override float GetInnerHeight(Element uimlElementAsking)
    {
        return GetOuterHeight() - TopCut - (PatchHeight - BottomCut) - Padding.Y - Padding.W;
    }


    public override Element GetElementMouseIsOver(Vector2 globalParentPosition, Camera2D cameraUsedToRender, Vector2 mousePosition)
    {
        if(!Visible)
        {
            return null;
        }
        Vector2 elementPosition = globalParentPosition + Position;
        Vector2 childPosition = new Vector2(elementPosition.X + Padding.X + LeftCut, elementPosition.Y + Padding.Y + TopCut);
        foreach (Element child in Children)
        {
            Element element = child.GetElementMouseIsOver(childPosition, cameraUsedToRender, mousePosition);
            if (element != null)
            {
                return element;
            }
        }

        return CapturesMouse && Visible &&
               mousePosition.X >= elementPosition.X && mousePosition.X <= elementPosition.X + GetOuterWidth() &&
               mousePosition.Y >= elementPosition.Y && mousePosition.Y <= elementPosition.Y + GetOuterHeight()
            ? this : null;
    }


    private void DrawCenter(Camera2D camera, int renderWidth, int renderHeight, Vector2 globalParentPosition)
    {
        int centerWidth = RightCut - LeftCut;
        int centerHeight = BottomCut - TopCut;
        int startOfRightCut = renderWidth - (PatchWidth - RightCut);
        int startOfBottomCut = renderHeight - (PatchHeight - BottomCut);
        for (int x = LeftCut; x < startOfRightCut; x += centerWidth)
        {
            for (int y = TopCut; y < startOfBottomCut; y += centerHeight)
            {
                int widthToUse = int.Min(centerWidth, startOfRightCut - x);
                int heightToUse = int.Min(centerHeight, startOfBottomCut - y);
                Rectangle source = new Rectangle(PatchX + LeftCut, PatchY + TopCut, (int)((widthToUse / (float) centerWidth) * centerWidth), (int)((heightToUse / (float)centerHeight) * centerHeight));
                Rectangle destination = new Rectangle((int)(globalParentPosition.X + Position.X) + x, (int)(globalParentPosition.Y + Position.Y) + y, widthToUse, heightToUse);
                camera.Draw(Texture, destination, source, Color.White);
            }
        }
    }


    private void DrawCorners(Camera2D camera, int renderWidth, int renderHeight, Vector2 globalParentPosition)
    {
        int leftCornerWidth = LeftCut;
        int rightCornerWidth = PatchWidth - RightCut;
        int topCornerHeight = TopCut;
        int bottomCornerHeight = PatchHeight - BottomCut;
        int rightCornerDestinationX = renderWidth - rightCornerWidth;
        int bottomCornerDestinationY = renderHeight - bottomCornerHeight;
        
        int baseX = (int)(globalParentPosition.X + Position.X);
        int baseY = (int)(globalParentPosition.Y + Position.Y);
            
        Rectangle topLeftCornerSource = new Rectangle(PatchX, PatchY, LeftCut, TopCut);
        Rectangle topLeftCornerDestination = new Rectangle(baseX, baseY, leftCornerWidth, topCornerHeight);
        camera.Draw(Texture, topLeftCornerDestination, topLeftCornerSource, Color.White);
        
        Rectangle topRightCornerSource = new Rectangle(PatchX + RightCut, PatchY, PatchWidth - RightCut, TopCut);
        Rectangle topRightCornerDestination = new Rectangle(baseX + rightCornerDestinationX, baseY, rightCornerWidth, topCornerHeight);
        camera.Draw(Texture, topRightCornerDestination, topRightCornerSource, Color.White);
            
        Rectangle bottomLeftCornerSource = new Rectangle(PatchX, PatchY + BottomCut, LeftCut, PatchHeight - BottomCut);
        Rectangle bottomLeftCornerDestination = new Rectangle(baseX, baseY + bottomCornerDestinationY, leftCornerWidth, bottomCornerHeight);
        camera.Draw(Texture, bottomLeftCornerDestination, bottomLeftCornerSource, Color.White);
            
        Rectangle bottomRightCornerSource = new Rectangle(PatchX + RightCut, PatchY + BottomCut, PatchWidth - RightCut, PatchHeight - BottomCut);
        Rectangle bottomRightCornerDestination = new Rectangle(baseX + rightCornerDestinationX, baseY + bottomCornerDestinationY, rightCornerWidth, bottomCornerHeight);
        camera.Draw(Texture, bottomRightCornerDestination, bottomRightCornerSource, Color.White);
        
    }


    private void DrawBars(Camera2D camera, int renderWidth, int renderHeight, Vector2 globalParentPosition)
    {
        int leftCornerWidth = LeftCut;
        int rightCornerWidth = PatchWidth - RightCut;
        int topCornerHeight = TopCut;
        int bottomCornerHeight = PatchHeight - BottomCut;
        
        if (ThreePartHorizontalBars)
        {
            int totalBarWidth = PatchWidth - LeftCut - (PatchWidth - RightCut);
            int leftPartXSource = PatchX + LeftCut;
            int leftPartWidthSource = leftPartXSource + BarLeftCut;
            int centerPartXSource = leftPartXSource + leftPartWidthSource;
            int centerPartWidth = BarRightCut - centerPartXSource;
            int leftPartWidthDestination = (totalBarWidth - centerPartWidth) / 2;
            int centerPartXDestination = (int)Position.X + LeftCut + leftPartWidthDestination;
            int rightPartXSource = centerPartXSource + centerPartWidth;
            int rightPartWidthSource = RightCut - rightPartXSource;
            int bottomBarYSource = PatchY + PatchHeight - (PatchHeight - BottomCut);
            int bottomBarYDestination = (int)Position.Y + PatchHeight - bottomCornerHeight;
            int leftPartXDestination = (int)Position.X + leftCornerWidth;

            for (int x = (int)Position.X + leftCornerWidth; x < centerPartXDestination; x += leftPartWidthSource)
            {
                int widthToUseDestination = int.Min(centerPartXDestination - x, leftPartWidthSource);
                int widthToUseSource = (int)((widthToUseDestination / (float)leftPartWidthSource) * leftPartWidthSource);
                
                Rectangle topBarSource = new Rectangle(leftPartXSource, PatchY, widthToUseSource, topCornerHeight);
                Rectangle topBarDestination = new Rectangle(leftPartXDestination, (int) Position.Y, widthToUseDestination, topCornerHeight);
                camera.Draw(Texture, topBarDestination, topBarSource, Color.White);
                
                Rectangle bottomBarSource = new Rectangle(leftPartXSource, bottomBarYSource, widthToUseSource, bottomCornerHeight);
                Rectangle bottomBarDestination = new Rectangle(leftPartXDestination, bottomBarYDestination, widthToUseDestination, bottomCornerHeight);
                camera.Draw(Texture, bottomBarDestination, bottomBarSource, Color.White);
            }
            for (int x = centerPartXDestination + centerPartWidth; x < renderWidth - rightCornerWidth; x += rightPartWidthSource)
            {
                int widthToUseDestination = int.Min(centerPartXDestination + centerPartWidth - x, rightPartWidthSource);
                int widthToUseSource = (int)((widthToUseDestination / (float)rightPartWidthSource) * rightPartWidthSource);
                
                Rectangle topBarSource = new Rectangle(leftPartXSource, PatchY, widthToUseSource, topCornerHeight);
                Rectangle topBarDestination = new Rectangle(x, (int) Position.Y, widthToUseDestination, topCornerHeight);
                camera.Draw(Texture, topBarDestination, topBarSource, Color.White);
                
                Rectangle bottomBarSource = new Rectangle(leftPartXSource, bottomBarYSource, widthToUseSource, topCornerHeight);
                Rectangle bottomBarDestination = new Rectangle(x, bottomBarYDestination, widthToUseDestination, bottomCornerHeight);
                camera.Draw(Texture, bottomBarDestination, bottomBarSource, Color.White);
            }
            
            Rectangle topCenterBarSource = new Rectangle(centerPartXSource, PatchY, centerPartWidth, topCornerHeight);
            Rectangle topCenterBarDestination = new Rectangle(centerPartXDestination, (int) Position.Y, centerPartWidth, topCornerHeight);
            camera.Draw(Texture, topCenterBarDestination, topCenterBarSource, Color.White);

            Rectangle bottomCenterBarSource = new Rectangle(centerPartXSource, bottomBarYSource, centerPartWidth, topCornerHeight);
            Rectangle bottomCenterBarDestination = new Rectangle(centerPartXDestination, bottomBarYDestination, centerPartWidth, topCornerHeight);
            camera.Draw(Texture, bottomCenterBarDestination, bottomCenterBarSource, Color.White);
        }
        else
        {
            int horizontalXSource = PatchX + LeftCut;
            int horizontalXDestination = (int)globalParentPosition.X + (int)Position.X + leftCornerWidth;
            int horizontalWidthSource = RightCut - LeftCut;
            int horizontalWidthDestination = renderWidth - leftCornerWidth - rightCornerWidth;
            int bottomBarYSource = PatchY + PatchHeight - (PatchHeight - BottomCut);
            int bottomBarYDestination = (int)globalParentPosition.Y + (int)Position.Y + renderHeight - bottomCornerHeight;

            Rectangle topBarSource = new Rectangle(horizontalXSource, PatchY, horizontalWidthSource, topCornerHeight);
            Rectangle topBarDestination = new Rectangle(horizontalXDestination, (int)globalParentPosition.Y + (int)Position.Y, horizontalWidthDestination, topCornerHeight);
            camera.Draw(Texture, topBarDestination, topBarSource, Color.White);

            Rectangle bottomBarSource = new Rectangle(horizontalXSource, bottomBarYSource, horizontalWidthSource, bottomCornerHeight);
            Rectangle bottomBarDestination = new Rectangle(horizontalXDestination, bottomBarYDestination, horizontalWidthDestination, bottomCornerHeight);
            camera.Draw(Texture, bottomBarDestination, bottomBarSource, Color.White);
        }
        
        if (ThreePartVerticalBars)
        {
            int topPartYSource = PatchY + TopCut;
            int topPartHeightSource = topPartYSource + BarTopCut;
            int middlePartYSource = topPartYSource + topPartHeightSource;
            int middlePartYDestination = (int)Position.Y + (renderHeight / 2);
            int middlePartHeight = BarBottomCut - middlePartYSource;
            int bottomPartYSource = middlePartYSource + middlePartHeight;
            int bottomPartHeightSource = BottomCut - bottomPartYSource;
            int rightBarXSource = PatchX + PatchWidth - (PatchWidth - RightCut);
            int rightBarXDestination = (int) Position.X + PatchWidth - rightCornerWidth;

            for (int y = (int)Position.Y + topCornerHeight; y < middlePartYDestination; y += topPartHeightSource)
            {
                int heightToUseDestination = int.Min(middlePartYDestination - y, topPartHeightSource);
                int heightToUseSource = (int)((heightToUseDestination / (float)topPartHeightSource) * topPartHeightSource);
                
                Rectangle leftBarSource = new Rectangle(topPartYSource, PatchY, heightToUseSource, topCornerHeight);
                Rectangle leftBarDestination = new Rectangle((int) Position.X, y, leftCornerWidth, heightToUseDestination);
                camera.Draw(Texture, leftBarDestination, leftBarSource, Color.White);
                
                Rectangle rightBarSource = new Rectangle(rightBarXSource, topPartYSource, rightCornerWidth, heightToUseSource);
                Rectangle rightBarDestination = new Rectangle(rightBarXDestination, y, rightCornerWidth, heightToUseDestination);
                camera.Draw(Texture, rightBarDestination, rightBarSource, Color.White);
            }
            for (int y = (int)Position.Y + middlePartYDestination + middlePartHeight; y < renderHeight - bottomCornerHeight; y += bottomPartHeightSource)
            {
                int heightToUseDestination = int.Min(renderHeight - bottomCornerHeight - y, bottomPartHeightSource);
                int heightToUseSource = (int)((heightToUseDestination / (float)bottomPartHeightSource) * bottomPartHeightSource);
                
                Rectangle leftBarSource = new Rectangle(PatchX, topPartYSource, leftCornerWidth, heightToUseSource);
                Rectangle leftBarDestination = new Rectangle((int) Position.X, y, leftCornerWidth, heightToUseDestination);
                camera.Draw(Texture, leftBarDestination, leftBarSource, Color.White);
                
                Rectangle rightBarSource = new Rectangle(rightBarXSource, bottomPartYSource, rightCornerWidth, heightToUseSource);
                Rectangle rightBarDestination = new Rectangle(rightBarXDestination, y, rightCornerWidth, heightToUseDestination);
                camera.Draw(Texture, rightBarDestination, rightBarSource, Color.White);
            }
            
            Rectangle leftMiddleBarSource = new Rectangle(PatchX, middlePartYSource, leftCornerWidth, middlePartHeight);
            Rectangle leftMiddleBarDestination = new Rectangle((int) Position.X, middlePartYDestination, leftCornerWidth, middlePartHeight);
            camera.Draw(Texture, leftMiddleBarDestination, leftMiddleBarSource, Color.White);

            Rectangle rightMiddleBarSource = new Rectangle(PatchX, middlePartYSource, rightCornerWidth, middlePartHeight);
            Rectangle rightMiddleBarDestination = new Rectangle(rightBarXDestination, middlePartYDestination, leftCornerWidth, middlePartHeight);
            camera.Draw(Texture, rightMiddleBarDestination, rightMiddleBarSource, Color.White);
        }
        else
        {
            int verticalYSource = PatchY + TopCut;
            int verticalYDestination = (int)globalParentPosition.Y + (int)Position.Y + TopCut;
            int verticalHeightSource = BottomCut - TopCut;
            int verticalHeightDestination = renderHeight - topCornerHeight - bottomCornerHeight;
            int rightBarXSource = PatchX + RightCut;
            int rightBarXDestination = (int)globalParentPosition.X + (int)Position.X + renderWidth - rightCornerWidth;

            Rectangle leftBarSource = new Rectangle(PatchX, verticalYSource, LeftCut, verticalHeightSource);
            Rectangle leftBarDestination = new Rectangle((int)globalParentPosition.X + (int)Position.X, verticalYDestination, leftCornerWidth, verticalHeightDestination);
            camera.Draw(Texture, leftBarDestination, leftBarSource, Color.White);

            Rectangle rightBarSource = new Rectangle(rightBarXSource, verticalYSource, rightCornerWidth, verticalHeightSource);
            Rectangle rightBarDestination = new Rectangle(rightBarXDestination, verticalYDestination, rightCornerWidth, verticalHeightDestination);
            camera.Draw(Texture, rightBarDestination, rightBarSource, Color.White);
        }
    }


    private bool IsValidDimensionValue(string value)
    {
        if (int.TryParse(value, out int intValue))
        {
            return intValue >= 0;
        }

        return false;
    }


    private void SetPatchWidth(string value)
    {
        PatchWidth = int.Parse(value);
    }


    private object GetPatchWidth()
    {
        return PatchWidth;
    }


    private void SetPatchHeight(string value)
    {
        PatchHeight = int.Parse(value);
    }


    private object GetPatchHeight()
    {
        return PatchHeight;
    }


    private void SetPatchX(string value)
    {
        PatchX = int.Parse(value);
    }

    private object GetPatchX()
    {
        return PatchX;
    }


    private void SetPatchY(string value)
    {
        PatchY = int.Parse(value);
    }


    private object GetPatchY()
    {
        return PatchY;
    }


    private void SetLeftCut(string value)
    {
        LeftCut = int.Parse(value);
    }


    private object GetLeftCut()
    {
        return LeftCut;
    }


    private void SetRightCut(string value)
    {
        RightCut = int.Parse(value);
    }


    private object GetRightCut()
    {
        return RightCut;
    }


    private void SetTopCut(string value)
    {
        TopCut = int.Parse(value);
    }


    private object GetTopCut()
    {
        return TopCut;
    }


    private void SetBottomCut(string value)
    {
        BottomCut = int.Parse(value);
    }


    private object GetBottomCut()
    {
        return BottomCut;
    }


    private void SetThreePartHorizontalBars(string value)
    {
        ThreePartHorizontalBars = bool.Parse(value);
    }


    private object GetThreePartHorizontalBars()
    {
        return ThreePartHorizontalBars;
    }


    private void SetBarLeftCut(string value)
    {
        BarLeftCut = int.Parse(value);
    }


    private object GetBarLeftCut()
    {
        return BarLeftCut;
    }


    private void SetBarRightCut(string value)
    {
        BarRightCut = int.Parse(value);
    }


    private object GetBarRightCut()
    {
        return BarRightCut;
    }


    private void SetThreePartVerticalBars(string value)
    {
        ThreePartVerticalBars = bool.Parse(value);
    }


    private object GetThreePartVerticalBars()
    {
        return ThreePartVerticalBars;
    }


    private void SetBarTopCut(string value)
    {
        BarTopCut = int.Parse(value);
    }


    private object GetBarTopCut()
    {
        return BarTopCut;
    }


    private void SetBarBottomCut(string value)
    {
        BarBottomCut = int.Parse(value);
    }


    private object GetBarBottomCut()
    {
        return BarBottomCut;
    }
}