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
    AcceptedAnswers: string list
    Marks: int
}
with
    member this.IsCorrect(studentAnswer: string) : bool =
        if String.IsNullOrWhiteSpace(studentAnswer) then
            false
        else
            let normalizedAnswer = studentAnswer.Trim()
            (this.CorrectAnswer :: this.AcceptedAnswers)
            |> List.exists (fun accepted ->
                String.Equals(accepted.Trim(), normalizedAnswer, StringComparison.OrdinalIgnoreCase))

let createMultipleChoiceQuestion (id: int) (text: string) (choices: string list) (correctAnswer: string) (marks: int) : Question =
    {
        Id = id
        Text = text
        Type = MultipleChoice
        Choices = choices
        CorrectAnswer = correctAnswer
        AcceptedAnswers = []
        Marks = marks
    }

let createWrittenQuestion (id: int) (text: string) (correctAnswer: string) (acceptedAnswers: string list) (marks: int) : Question =
    {
        Id = id
        Text = text
        Type = Written
        Choices = []
        CorrectAnswer = correctAnswer
        AcceptedAnswers = acceptedAnswers
        Marks = marks
    }

