module Question

open System

type QuestionType =
    | MultipleChoice
    | Written

type Question = {
    Id: int
    Text: string
    Type: QuestionType
    Choices: string list
    CorrectAnswer: string
    Marks: int
}
with
    member this.IsCorrect(studentAnswer: string) : bool =
        String.Equals(this.CorrectAnswer.Trim(), studentAnswer.Trim(), StringComparison.OrdinalIgnoreCase)

let createMultipleChoiceQuestion (id: int) (text: string) (choices: string list) (correctAnswer: string) (marks: int) : Question =
    {
        Id = id
        Text = text
        Type = MultipleChoice
        Choices = choices
        CorrectAnswer = correctAnswer
        Marks = marks
    }

let createWrittenQuestion (id: int) (text: string) (correctAnswer: string) (marks: int) : Question =
    {
        Id = id
        Text = text
        Type = Written
        Choices = []
        CorrectAnswer = correctAnswer
        Marks = marks
    }

