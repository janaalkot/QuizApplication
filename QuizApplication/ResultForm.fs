module ResultForm

open System
open System.Drawing
open System.Windows.Forms

let createResultForm
    (studentName: string)
    (score: int)
    (totalMarks: int)
    (percentage: float)
    (feedback: string)
    (onTakeNewQuiz: unit -> unit)
    (onExit: unit -> unit) =

    let form = new Form()
    form.Text <- "Quiz Results"
    form.Size <- Size(800, 500)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Color.White
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    let titleLabel = new Label()
    titleLabel.Text <- "Quiz Results"
    titleLabel.Font <- new Font("Arial", 26.0f, FontStyle.Bold)
    titleLabel.Size <- Size(740, 50)
    titleLabel.Location <- Point(20, 50)
    titleLabel.TextAlign <- ContentAlignment.MiddleCenter

    let studentLabel = new Label()
    studentLabel.Text <- sprintf "Student: %s" studentName
    studentLabel.Font <- new Font("Arial", 14.0f)
    studentLabel.Size <- Size(740, 35)
    studentLabel.Location <- Point(20, 125)
    studentLabel.TextAlign <- ContentAlignment.MiddleCenter

    let scoreLabel = new Label()
    scoreLabel.Text <- sprintf "Score: %d / %d" score totalMarks
    scoreLabel.Font <- new Font("Arial", 20.0f, FontStyle.Bold)
    scoreLabel.Size <- Size(740, 40)
    scoreLabel.Location <- Point(20, 175)
    scoreLabel.TextAlign <- ContentAlignment.MiddleCenter

    let percentageLabel = new Label()
    percentageLabel.Text <- sprintf "Percentage: %.1f%%" percentage
    percentageLabel.Font <- new Font("Arial", 16.0f)
    percentageLabel.Size <- Size(740, 35)
    percentageLabel.Location <- Point(20, 225)
    percentageLabel.TextAlign <- ContentAlignment.MiddleCenter

    let feedbackColor =
        if percentage >= 75.0 then Color.DarkGreen
        elif percentage >= 50.0 then Color.DarkOrange
        else Color.Firebrick

    let feedbackLabel = new Label()
    feedbackLabel.Text <- feedback
    feedbackLabel.Font <- new Font("Arial", 18.0f, FontStyle.Bold)
    feedbackLabel.ForeColor <- feedbackColor
    feedbackLabel.Size <- Size(740, 40)
    feedbackLabel.Location <- Point(20, 275)
    feedbackLabel.TextAlign <- ContentAlignment.MiddleCenter

    let takeNewQuizButton = new Button()
    takeNewQuizButton.Text <- "Take New Quiz"
    takeNewQuizButton.Font <- new Font("Arial", 12.0f, FontStyle.Bold)
    takeNewQuizButton.Size <- Size(180, 45)
    takeNewQuizButton.Location <- Point(210, 355)

    takeNewQuizButton.Click.Add(fun _ ->
        onTakeNewQuiz ()
    )

    let exitButton = new Button()
    exitButton.Text <- "Exit"
    exitButton.Font <- new Font("Arial", 12.0f)
    exitButton.Size <- Size(150, 45)
    exitButton.Location <- Point(420, 355)

    exitButton.Click.Add(fun _ ->
        onExit ()
    )

    form.Controls.Add(titleLabel)
    form.Controls.Add(studentLabel)
    form.Controls.Add(scoreLabel)
    form.Controls.Add(percentageLabel)
    form.Controls.Add(feedbackLabel)
    form.Controls.Add(takeNewQuizButton)
    form.Controls.Add(exitButton)

    form.AcceptButton <- takeNewQuizButton

    form
