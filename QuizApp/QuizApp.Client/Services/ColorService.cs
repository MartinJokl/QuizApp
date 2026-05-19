namespace QuizApp.Client.Services;

public class ColorService
{
    public string GetColorFromIndex(int index, bool shadow)
    {
        return index switch
        {
            0 => shadow ? "shadow-red-950" : "bg-red-800",
            1 => shadow ? "shadow-blue-950" : "bg-blue-800",
            2 => shadow ? "shadow-green-950" : "bg-green-800",
            _ => shadow ? "shadow-yellow-950" : "bg-yellow-700",
        };
    }
}