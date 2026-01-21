using UnityEngine;

[CreateAssetMenu(fileName = "NewQuestion", menuName = "Quiz/Question")]
public class QuestionSO : ScriptableObject
{
    [TextArea(2, 4)]
    public string questionText;

    public string[] options = new string[4];

    [Range(0, 3)]
    public int correctAnswerIndex;

    public float timeLimit = 10f;

    [Header("Optional")]
    public string category;
    public int difficulty = 1;
}
