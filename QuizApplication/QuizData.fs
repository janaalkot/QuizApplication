module QuizData

open Question

//shams

let questions =
    Map.ofList [
<<<<<<< Updated upstream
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
=======
        (1, createMultipleChoiceQuestion
            1
            "Where is Gamora? Who is Gamora? What does Drax ask next?"
            ["How is Gamora?"; "Why is Gamora?"; "When is Gamora?"; "Which Gamora?"]
            "Why is Gamora?"
            2)

        (2, createMultipleChoiceQuestion
            2
            "What does Rocket want to buy from Bucky in Infinity War?"
            ["His gun"; "His arm"; "His jacket"; "His hair"]
            "His arm"
            2)

        (3, createWrittenQuestion
            3
            "What is the username of the Fortnite player Thor threatens in Endgame?"
            "NoobMaster69"
            [
                "noobmaster69"
                "Noob Master 69"
                "NoobMaster 69"
            ]
            2)

        (4, createMultipleChoiceQuestion
            4
            "Who does the Quinjet recognize as the Strongest Avenger in Thor: Ragnarok?"
            ["Thor"; "Iron Man"; "Hulk"; "Captain America"]
            "Hulk"
            2)
    ]
>>>>>>> Stashed changes
