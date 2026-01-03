using Raylib_cs;

class ScrollbarY : GuiElement
{
    bool dragging = false;
    GuiElement content;

    public ScrollbarY(GuiElement content)
    {
        this.content = content;
    }

    protected override void OnUpdate()
    {
        var height = content.GetHeight();

        if (rect.Width < height)
        {
            float scale = height / rect.Height;
            float iscale = rect.Height / height;
            var amount = rect.Height / height;

            Clear(Color.White);
            if (IsMouseButtonPressed(MouseButton.Left))
            {
                dragging = true;
            }
            if (IsMouseButtonDown(MouseButton.Left) && dragging)
            {
                content.scrollY = (GetMousePosition().Y - rect.Height * amount * 0.5f) * scale;
                if (content.scrollY < 0) { content.scrollY = 0; }
                if (content.scrollY > height - rect.Height) { content.scrollY = height - rect.Height; }
            }
            if (IsMouseButtonReleased(MouseButton.Left))
            {
                dragging = false;
            }

            DrawRect(new Rectangle(
                0,
                content.scrollY * iscale,
                guiStyle!.scrollSize,
                rect.Height * amount), Color.DarkGray);
        }
    }
}
