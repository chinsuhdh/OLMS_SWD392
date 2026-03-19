using System;
using System.Collections.Generic;

namespace OLMS_Entities.Models;

public partial class Question
{
    public int QuestionId { get; set; }

    public string QuestionText { get; set; } = null!;

    public string? OptionA { get; set; }

    public string? OptionB { get; set; }

    public string? OptionC { get; set; }

    public string? OptionD { get; set; }

    public string? CorrectAnswer { get; set; }

    public double? Points { get; set; }

    public int? QuizId { get; set; }

    public virtual Quiz? Quiz { get; set; }
}
