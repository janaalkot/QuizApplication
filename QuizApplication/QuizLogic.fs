module QuizLogic

open Question

//all team members


let checkAnswer (question: Question) (answer: string) =
    if question.IsCorrect(answer) then
        question.Marks
    else
        0


let calculateScore
    (questions: Map<int, Question>)
    (answers: Map<int, string>) =

    questions
    |> Map.fold (fun total questionId question ->
        match Map.tryFind questionId answers with
        | Some answer ->
            total + checkAnswer question answer

        | None ->
            total
    ) 0

    

let calculateTotalMarks (questions: Map<int, Question>) =
    questions
    |> Map.fold (fun total _ question ->
        total + question.Marks
    ) 0

let calculatePercentage score totalMarks =
    if totalMarks = 0 then
        0.0
    else
        (float score / float totalMarks) * 100.0
    
let getFeedback percentage =
    match percentage with
    | p when p >= 90.0 -> "Excellent!"
    | p when p >= 75.0 -> "Very Good!"
    | p when p >= 50.0 -> "Good!"
    | _ -> "Needs Improvement"
