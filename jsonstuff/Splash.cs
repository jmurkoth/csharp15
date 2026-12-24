using Spectre.Console;
public  class Splash
{
    public  void Show()
    {
      
            var figlet = new FigletText("Hello, JSON Stuff 2026!");
            
            AnsiConsole.Write(figlet);
    }
}