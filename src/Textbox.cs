using Raylib_cs;

class Textbox : ReadOnlyTextbox
{
    public Textbox(string text) : base(text) { }

    void DeleteBetweenCursors(Cursor c1, Cursor c2)
    {
        if (c1.y == c2.y)
        {
            var line = lines[c1.y];
            lines[c1.y] = line[..c1.x] + line[c2.x..];
        }
        else
        {
            var line = lines[c1.y][..c1.x] + lines[c2.y][c2.x..];
            lines = [.. lines[..c1.y], line, .. lines[(c2.y + 1)..]];
        }
    }

    void DeleteBetweenCursors()
    {
        if (!cursors.IsEqual())
        {
            var (c1, c2) = cursors.Order();
            DeleteBetweenCursors(c1, c2);
            cursors.Set(c1);
        }
    }

    void Backspace()
    {
        if (cursors.IsEqual())
        {
            var c2 = cursors.MainCursor();
            var c1 = MoveCursorLeft(c2);
            DeleteBetweenCursors(c1, c2);
            cursors.Set(c1);
        }
        else
        {
            DeleteBetweenCursors();
        }
    }

    void Insert(char c)
    {
        DeleteBetweenCursors();
        var mc = cursors.MainCursor();
        if (c == '\n')
        {
            var l1 = lines[mc.y][..mc.x];
            var l2 = lines[mc.y][mc.x..];
            lines = [.. lines[..mc.y], l1, l2, .. lines[(mc.y + 1)..]];
        }
        else if (c == '\t')
        {
            Insert("    ");
        }
        else
        {
            lines[mc.y] = lines[mc.y][..mc.x] + c + lines[mc.y][mc.x..];
        }
        cursors.Set(MoveCursorRight(mc));
    }

    void Insert(string s)
    {
        foreach (var c in s)
        {
            Insert(c);
        }
    }

    Cursor PutCursorOnLines(Cursor cursor)
    {
        if (cursor.x >= lines[cursor.y].Length)
        {
            return new Cursor(lines[cursor.y].Length, cursor.y);
        }
        return cursor;
    }

    Cursor MoveCursorLeft(Cursor cursor)
    {
        cursor = PutCursorOnLines(cursor);
        var x = cursor.x - 1;
        if (x >= 0)
        {
            return new Cursor(x, cursor.y);
        }
        if (cursor.y > 0)
        {
            return new Cursor(lines[cursor.y - 1].Length, cursor.y - 1);
        }
        return new Cursor(0, 0);
    }

    Cursor MoveCursorRight(Cursor cursor)
    {
        cursor = PutCursorOnLines(cursor);
        var x = cursor.x + 1;
        if (x <= lines[cursor.y].Length)
        {
            return new Cursor(x, cursor.y);
        }
        if (cursor.y < lines.Length - 1)
        {
            return new Cursor(0, cursor.y + 1);
        }
        return new Cursor(lines[^1].Length, lines.Length - 1);
    }

    Cursor MoveCursorUp(Cursor cursor)
    {
        if (cursor.y > 0)
        {
            return new Cursor(cursor.x, cursor.y - 1);
        }
        return cursor;
    }

    Cursor MoveCursorDown(Cursor cursor)
    {
        if (cursor.y < lines.Length - 1)
        {
            return new Cursor(cursor.x, cursor.y + 1);
        }
        return cursor;
    }

    protected override void OnKeys()
    {
        if (IsControl())
        {
            if (IsKeyPressed(KeyboardKey.V))
            {
                var text = GetClipboardText();
                if (text != null)
                {
                    Insert(text);
                }
            }
        }
        else
        {
            if (IsKeyPressed(KeyboardKey.Left))
            {
                cursors.Set(MoveCursorLeft(cursors.MainCursor()));
            }
            if (IsKeyPressed(KeyboardKey.Right))
            {
                cursors.Set(MoveCursorRight(cursors.MainCursor()));
            }
            if (IsKeyPressed(KeyboardKey.Up))
            {
                cursors.Set(MoveCursorUp(cursors.MainCursor()));
            }
            if (IsKeyPressed(KeyboardKey.Down))
            {
                cursors.Set(MoveCursorDown(cursors.MainCursor()));
            }
            foreach (var c in GetTextInput())
            {
                Insert(c);
            }
            if (IsKeyPressed(KeyboardKey.Enter))
            {
                Insert('\n');
            }
            if (IsKeyPressed(KeyboardKey.Backspace))
            {
                Backspace();
            }
            if (IsKeyPressed(KeyboardKey.Tab))
            {
                Insert("    ");
            }
        }
    }
}
