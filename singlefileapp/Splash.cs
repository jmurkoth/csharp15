using Spectre.Console;
public  class Splash
{
    public  void Show()
    {
      
            var figlet = new FigletText("Hello, World!");
            
            AnsiConsole.Write(figlet);
    }
}