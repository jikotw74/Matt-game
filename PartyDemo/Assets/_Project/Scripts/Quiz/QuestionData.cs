using System;

[Serializable]
public struct QuestionData
{
    public string questionText;
    public string option0;
    public string option1;
    public string option2;
    public string option3;
    public int correctAnswerIndex;
    public float timeLimit;

    public static QuestionData FromSO(QuestionSO so)
    {
        return new QuestionData
        {
            questionText = so.questionText,
            option0 = so.options.Length > 0 ? so.options[0] : "",
            option1 = so.options.Length > 1 ? so.options[1] : "",
            option2 = so.options.Length > 2 ? so.options[2] : "",
            option3 = so.options.Length > 3 ? so.options[3] : "",
            correctAnswerIndex = so.correctAnswerIndex,
            timeLimit = so.timeLimit
        };
    }

    public string GetOption(int index)
    {
        return index switch
        {
            0 => option0,
            1 => option1,
            2 => option2,
            3 => option3,
            _ => ""
        };
    }
}

public enum QuizState
{
    Idle,
    ShowingQuestion,
    WaitingBuzzIn,
    WaitingAnswer,
    ShowingAnswer,
    Ended
}

public enum LobbyState
{
    Waiting,
    Countdown,
    Starting,
    InGame
}
