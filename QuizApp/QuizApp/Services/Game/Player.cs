namespace QuizApp.Services.Game;

public class Player(string name)
{
    public int Points { get; set; }
    public string Name { get; set; } = name;

    public int? lastAnswer;
    public int lastQuestionAnswered = -1;
    public int answerTime;
}
