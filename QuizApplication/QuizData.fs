module QuizData

open Question

//shams

let questions =
    Map.ofList [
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

        (5, createWrittenQuestion
            5
            "Complete Tony Stark's quote: I love you..."
            "3000"
            [
                "Three thousand"
                "3,000"
                "I love you 3000"
            ]
            2)

        (6, createWrittenQuestion
            6
            "What is the name of Thor and Loki's escape trick in Thor: Ragnarok?"
            "Get Help"
            [
                "get help"
                "GetHelp"
                "Get help!"
            ]
            2)
    ]

let getQuestion questionId = Map.tryFind questionId questions