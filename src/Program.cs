using Raylib_cs;

class Program
{
    static void Main()
    {
        var graphics = new GuiElements("Gui");
        graphics.AddWithScroll(new Textbox(File.ReadAllText("src/ReadOnlyTextbox.cs")) { rect = new Rectangle(100, 100, 800, 800) });
        graphics.AddWithScroll(new Textbox(File.ReadAllText("src/Textbox.cs")) { rect = new Rectangle(500, 500, 800, 800) });
        graphics.Run();
    }
}
