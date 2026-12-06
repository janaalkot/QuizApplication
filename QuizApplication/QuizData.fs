module QuizData

open Question

//shams

let questions =
    Map.ofList [
        (1, createMultipleChoiceQuestion
            1
            "What is 5 + 3?"
            ["6"; "7"; "8"; "9"]
            "8"
            2)

        (2, createMultipleChoiceQuestion
            2
            "What is the capital of Egypt?"
            ["Alexandria"; "Cairo"; "Giza"; "Luxor"]
            "Cairo"
            2)

        (3, createWrittenQuestion
            3
            "What is a variable in programming?"
            "A named storage location for data"
            [
                "A variable is a named storage location"
                "A named place to store data"
                "A named place to store information"
            ]
            2)
    ]