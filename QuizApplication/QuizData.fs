module QuizData

open Question

//shams

let questions =
    Map.ofList [
        (1, {
            Id = 1
            Text = "What is 5 + 3?"
            Type = MultipleChoice
            Choices = ["6"; "7"; "8"; "9"]
            CorrectAnswer = "8"
            AcceptedAnswers = []
            Marks = 2
        })

        (2, {
            Id = 2
            Text = "What is the capital of Egypt?"
            Type = MultipleChoice
            Choices = ["Alexandria"; "Cairo"; "Giza"; "Luxor"]
            CorrectAnswer = "Cairo"
            AcceptedAnswers = []
            Marks = 2
        })

        (3, {
            Id = 3
            Text = "What is a variable in programming?"
            Type = Written
            Choices = []
            CorrectAnswer = "A named storage location for data"
            AcceptedAnswers = [ "A named storage location for data" ;"A variable is a named storage location" ;"A named place to store data" ;"A named place to store information"]
            Marks = 2
        })
    ]

let getQuestion questionId = Map.tryFind questionId questions