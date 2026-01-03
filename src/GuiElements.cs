using Raylib_cs;
using System.Numerics;
using System.Runtime.InteropServices;

class GuiStyle
{
    public int fontSize = 40;
    public int lineSize = 50;
    public int border = 30;
    public int scrollSize = 35;
    public float spacing = 0.5f;
    float space;
    Font font;

    public float GetSpace(float scale = 1)
    {
        return space * scale;
    }

    public float MeasureText(string text, float scale = 1)
    {
        return Raylib.MeasureTextEx(font, text, fontSize * scale, spacing).X + spacing * scale;
    }

    public void DrawRectLines(Rectangle rect, float lineThick, Color color)
    {
        Raylib.DrawRectangleLinesEx(rect, lineThick, color);
    }

    public void DrawText(Vector2 position, string text, Color color, float scale = 1)
    {
        Raylib.DrawTextEx(font, text, position, fontSize * scale, spacing * scale, color);
    }

    public GuiStyle()
    {
        var cps = new List<int>();
        for (int cp = 32; cp <= 126; cp++) cps.Add(cp);
        cps.Add(0x25B6); // ▶
        cps.Add(0x25BC); // ▼
        int[] codepoints = cps.ToArray();

        font = Raylib.LoadFontEx(
            "JetBrainsMono-Medium.ttf",
            fontSize,
            codepoints,
            codepoints.Length
        );
        space = MeasureText(" ");
    }
}

abstract class GuiElement
{
    public GuiStyle? guiStyle;
    public float scrollY;
    public Rectangle rect;
    public bool selected;
    public bool mouseOver;
    Camera2D cam;

    public virtual float GetWidth()
    {
        return rect.Width;
    }

    public virtual float GetHeight()
    {
        return rect.Height;
    }

    protected abstract void OnUpdate();

    public void Update()
    {
        cam.Offset = rect.Position;
        cam.Target = new Vector2(0, scrollY);
        cam.Rotation = 0;
        cam.Zoom = 1;
        Raylib.BeginScissorMode((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height);
        Raylib.BeginMode2D(cam);
        OnUpdate();
        Raylib.EndMode2D();
        Raylib.EndScissorMode();
        Raylib.DrawRectangleLinesEx(rect, 4, selected ? Color.SkyBlue : Color.DarkGray);
    }

    protected Vector2 GetMousePosition()
    {
        return Raylib.GetScreenToWorld2D(Raylib.GetMousePosition(), cam);
    }

    protected void Clear(Color color)
    {
        Raylib.ClearBackground(color);
    }

    protected IEnumerable<char> GetTextInput()
    {
        int key;
        while ((key = Raylib.GetCharPressed()) != 0)
        {
            yield return (char)key;
        }
    }

    protected bool IsKeyPressed(KeyboardKey key)
    {
        return selected && (Raylib.IsKeyPressed(key) || Raylib.IsKeyPressedRepeat(key));
    }

    protected bool IsMouseButtonPressed(MouseButton button)
    {
        return selected && Raylib.IsMouseButtonPressed(button);
    }

    protected bool IsMouseButtonDown(MouseButton button)
    {
        return Raylib.IsMouseButtonDown(button);
    }

    protected bool IsMouseButtonReleased(MouseButton button)
    {
        return Raylib.IsMouseButtonReleased(button);
    }

    protected bool IsMouseOverRect(Rectangle rect)
    {
        return mouseOver && Raylib.CheckCollisionPointRec(GetMousePosition(), rect);
    }

    protected bool IsLeftClickOverRect(Rectangle rect)
    {
        return IsMouseButtonPressed(MouseButton.Left) && IsMouseOverRect(rect);
    }

    protected bool IsControl()
    {
        return selected && (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl));
    }

    protected void SetClipboardText(string text)
    {
        Raylib.SetClipboardText(text);
    }

    protected string? GetClipboardText()
    {
        unsafe
        {
            sbyte* ptr = Raylib.GetClipboardText();
            if (ptr != null)
            {
                return Marshal.PtrToStringUTF8((IntPtr)ptr);
            }
            return null;
        }
    }

    protected void DrawRect(Rectangle rect, Color color)
    {
        Raylib.DrawRectangle((int)rect.X, (int)rect.Y, (int)rect.Width, (int)rect.Height, color);
    }
}

class GuiElements
{
    GuiStyle guiStyle;
    List<GuiElement> elements = [];

    public GuiElements(string title)
    {
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.InitWindow(1000, 800, title);
        Raylib.MaximizeWindow();
        Raylib.SetTargetFPS(60);
        guiStyle = new GuiStyle();
    }

    public void AddWithScroll(GuiElement guiElement)
    {
        elements.Add(guiElement);
        guiElement.guiStyle = guiStyle;
        var r = guiElement.rect;
        var scrollRect = new Rectangle(r.X + r.Width - guiStyle.scrollSize, r.Y, guiStyle.scrollSize, r.Height);
        elements.Add(new ScrollbarY(guiElement) { rect = scrollRect, guiStyle = guiStyle });
    }

    GuiElement? GetElementAtPosition(Vector2 position)
    {
        for (var i = elements.Count - 1; i >= 0; i--)
        {
            if (Raylib.CheckCollisionPointRec(position, elements[i].rect))
            {
                return elements[i];
            }
        }
        return null;
    }

    public void Run()
    {
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.LightGray);

            var element = GetElementAtPosition(Raylib.GetMousePosition());
            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                foreach (var e in elements)
                {
                    e.selected = false;
                }
                element?.selected = true;
            }

            foreach (var e in elements)
            {
                e.mouseOver = false;
            }
            element?.mouseOver = true;

            foreach (var e in elements)
            {
                e.Update();
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
