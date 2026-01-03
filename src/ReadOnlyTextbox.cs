using Raylib_cs;
using System.Numerics;

struct Cursor(int x, int y)
{
    public int x = x;
    public int y = y;
}

class Cursors
{
    Cursor c1 = new(0, 0);
    Cursor c2 = new(0, 0);

    public bool IsEqual()
    {
        return c1.y == c2.y && c1.x == c2.x;
    }

    public (Cursor, Cursor) Order()
    {
        if (c2.y > c1.y)
        {
            return (c1, c2);
        }
        if (c1.y > c2.y)
        {
            return (c2, c1);
        }
        if (c2.x > c1.x)
        {
            return (c1, c2);
        }
        return (c2, c1);
    }

    public void Set(Cursor cursor)
    {
        c1 = cursor;
        c2 = cursor;
    }

    public void SetEnd(Cursor cursor)
    {
        c2 = cursor;
    }

    public Cursor MainCursor()
    {
        return c2;
    }
}

class ReadOnlyTextbox : GuiElement
{
    protected string[] lines;
    protected Cursors cursors = new();
    bool dragging = false;

    public ReadOnlyTextbox(string text)
    {
        lines = text.Replace("\t", "     ").Split('\n');
    }

    protected virtual void DrawText()
    {
        for (var i = 0; i < lines.Length; i++)
        {
            guiStyle!.DrawText(new(guiStyle.border, i * guiStyle.lineSize + guiStyle.border), lines[i], Color.Black);
        }
    }

    string GetLine(int x, int y)
    {
        var line = lines[y];
        return line[..(x >= line.Length ? line.Length : x)];
    }

    Vector2 GetCursorPosition(int cx, int cy)
    {
        float x = guiStyle!.MeasureText(GetLine(cx, cy)) + guiStyle.border;
        float y = cy * guiStyle.lineSize + guiStyle.border;
        return new(x, y);
    }

    Vector2 GetCursorPosition(Cursor cursor)
    {
        return GetCursorPosition(cursor.x, cursor.y);
    }

    Cursor GetCursorsFromPosition(Vector2 position)
    {
        var y = (int)((position.Y - guiStyle!.border) / guiStyle.lineSize);
        if (y < 0)
        {
            return new(0, 0);
        }
        if (y >= lines.Length)
        {
            return new(lines[^1].Length, lines.Length - 1);
        }
        var line = lines[y];
        for (var i = 1; i < line.Length; i++)
        {
            var width = guiStyle.MeasureText(line[..i]) + guiStyle.border;
            if (width > position.X)
            {
                return new(i - 1, y);
            }
        }
        return new(line.Length, y);
    }

    public string? GetSelected()
    {
        if (cursors.IsEqual())
        {
            return null;
        }
        else
        {
            var (c1, c2) = cursors.Order();
            if (c1.y == c2.y)
            {
                return lines[c1.y][c1.x..c2.x];
            }
            else
            {
                StringWriter writer = new();
                writer.WriteLine(lines[c1.y][c1.x..]);
                for (var i = c1.y + 1; i < c2.y; i++)
                {
                    writer.WriteLine(lines[i]);
                }
                writer.Write(lines[c2.y][..c2.x]);
                return writer.ToString();
            }
        }
    }

    protected virtual void OnKeys()
    {

    }

    protected override void OnUpdate()
    {
        Clear(Color.White);
        if (IsMouseButtonPressed(MouseButton.Left))
        {
            cursors.Set(GetCursorsFromPosition(GetMousePosition()));
            dragging = true;
        }
        if (IsMouseButtonDown(MouseButton.Left) && dragging)
        {
            cursors.SetEnd(GetCursorsFromPosition(GetMousePosition()));
        }
        if (IsMouseButtonReleased(MouseButton.Left) && dragging)
        {
            cursors.SetEnd(GetCursorsFromPosition(GetMousePosition()));
            dragging = false;
        }
        if (IsControl())
        {
            if (IsKeyPressed(KeyboardKey.C))
            {
                var selected = GetSelected();
                if (selected != null)
                {
                    SetClipboardText(selected);
                }
            }
        }

        var (c1, c2) = cursors.Order();
        var p1 = GetCursorPosition(c1);
        var p2 = GetCursorPosition(c2);
        var selectedColor = selected ? new Color(0.8f, 0.8f, 1f) : new Color(0.9f, 0.9f, 1);
        if (c1.y == c2.y)
        {
            DrawRect(new Rectangle(p1.X, p1.Y, p2.X - p1.X, guiStyle!.fontSize), selectedColor);
        }
        else
        {
            var p1end = GetCursorPosition(lines[c1.y].Length, c1.y);
            DrawRect(new Rectangle(p1.X, p1.Y, p1end.X - p1.X, guiStyle!.fontSize), selectedColor);
            for (var y = c1.y + 1; y < c2.y; y++)
            {
                var a = GetCursorPosition(0, y);
                var b = GetCursorPosition(lines[y].Length, y);
                DrawRect(new Rectangle(a.X, a.Y, b.X - a.X, guiStyle.fontSize), selectedColor);
            }
            var p2start = GetCursorPosition(0, c2.y);
            DrawRect(new Rectangle(p2start.X, p2.Y, p2.X - p2start.X, guiStyle.fontSize), selectedColor);
        }

        OnKeys();
        DrawText();

        if (selected)
        {
            var pos = GetCursorPosition(cursors.MainCursor());
            DrawRect(new Rectangle(pos.X, pos.Y, 2, guiStyle.fontSize), Color.Black);
        }
    }

    public override float GetWidth()
    {
        return lines.Select(l => guiStyle!.MeasureText(l)).Max() + guiStyle!.border * 2;
    }

    public override float GetHeight()
    {
        return lines.Length * guiStyle!.lineSize + guiStyle.border * 2;

    }
}
