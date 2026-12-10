module QuizTests

open Xunit
open Question
open QuizLogic

// Sample questions for testing
let mcq = createMultipleChoiceQuestion 1 "What is 5 + 3?" ["6"; "7"; "8"; "9"] "8" 2
let written = createWrittenQuestion 2 "Name of |> operator?" "pipe" ["pipe operator"; "pipeline"] 2

let sampleQuestions = Map.ofList [ (1, mcq); (2, written) ]


[<Fact>]
let ``MCQ accepts correct choice and rejects wrong choice`` () =
    Assert.True(mcq.IsCorrect "8")
    Assert.False(mcq.IsCorrect "6")

[<Fact>]
let ``Written answer ignores case and extra spaces`` () =
    Assert.True(written.IsCorrect "  PIPE  ")

[<Fact>]
let ``Written question accepts alternative answers`` () =
    Assert.True(written.IsCorrect "pipe operator")
    Assert.False(written.IsCorrect "arrow")

[<Fact>]
let ``Empty or whitespace answer is wrong`` () =
    Assert.False(mcq.IsCorrect "")
    Assert.False(written.IsCorrect "   ")

[<Fact>]
let ``checkAnswer returns marks when correct and 0 when wrong`` () =
    Assert.Equal(2, checkAnswer mcq "8")
    Assert.Equal(0, checkAnswer mcq "7")

[<Fact>]
let ``calculateScore gives full marks when all answers are correct`` () =
    let answers = Map.ofList [ (1, "8"); (2, "pipe") ]
    Assert.Equal(4, calculateScore sampleQuestions answers)

[<Fact>]
let ``calculateScore handles partial and unanswered questions`` () =
    let answers = Map.ofList [ (1, "8") ] // question 2 not answered
    Assert.Equal(2, calculateScore sampleQuestions answers)

[<Fact>]
let ``calculateTotalMarks sums marks of all questions`` () =
    Assert.Equal(4, calculateTotalMarks sampleQuestions)

[<Fact>]
let ``calculatePercentage computes percentage and handles zero total`` () =
    Assert.Equal(50.0, calculatePercentage 2 4)
    Assert.Equal(0.0, calculatePercentage 0 0)

[<Fact>]
let ``getFeedback returns the right message for each grade level`` () =
    Assert.Equal("Excellent!", getFeedback 90.0)
    Assert.Equal("Very Good!", getFeedback 75.0)
    Assert.Equal("Good!", getFeedback 50.0)
    Assert.Equal("Needs Improvement", getFeedback 40.0)

[<Fact>]
let ``QuizData contains both MCQ and Written questions`` () =
    let all = QuizData.questions |> Map.toList |> List.map snd
    Assert.Contains(all, fun q -> q.Type = MultipleChoice)
    Assert.Contains(all, fun q -> q.Type = Written)
