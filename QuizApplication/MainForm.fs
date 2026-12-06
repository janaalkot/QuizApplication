
module MainForm

open System
open System.Drawing
open System.Windows.Forms
open Question

let createMainForm
    (studentName: string)
    (questions: Map<int, Question>)
    (onSubmit: Map<int, string> -> unit) =

    let questionList = questions |> Map.toList
    let totalQuestions = questionList.Length

    let mutable currentIndex = 0
    let mutable answers: Map<int, string> = Map.empty

    let mutable radioButtons: RadioButton list = []
    let mutable answerTextBox: TextBox option = None

    let form = new Form()
    form.Text <- "Quiz Application"
    form.Size <- Size(850, 600)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Color.White
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    let studentLabel = new Label()
    studentLabel.Text <- sprintf "Student: %s" studentName
    studentLabel.Font <- new Font("Arial", 11.0f, FontStyle.Bold)
    studentLabel.AutoSize <- true
    studentLabel.Location <- Point(30, 25)

    let counterLabel = new Label()
    counterLabel.Font <- new Font("Arial", 11.0f)
    counterLabel.AutoSize <- true
    counterLabel.Location <- Point(30, 70)

    let progressBar = new ProgressBar()
    progressBar.Location <- Point(30, 105)
    progressBar.Size <- Size(760, 20)
    progressBar.Minimum <- 0

    if totalQuestions > 0 then
        progressBar.Maximum <- totalQuestions

    let questionLabel = new Label()
    questionLabel.Font <- new Font("Arial", 16.0f, FontStyle.Bold)
    questionLabel.Location <- Point(30, 155)
    questionLabel.Size <- Size(760, 80)

    let answerPanel = new Panel()
    answerPanel.Location <- Point(30, 245)
    answerPanel.Size <- Size(760, 200)
    answerPanel.AutoScroll <- true

    let previousButton = new Button()
    previousButton.Text <- "Previous"
    previousButton.Size <- Size(120, 40)
    previousButton.Location <- Point(30, 475)

    let nextButton = new Button()
    nextButton.Text <- "Next"
    nextButton.Size <- Size(120, 40)
    nextButton.Location <- Point(540, 475)

    let submitButton = new Button()
    submitButton.Text <- "Submit Quiz"
    submitButton.Size <- Size(120, 40)
    submitButton.Location <- Point(670, 475)

    let saveAnswer () =
        if totalQuestions > 0 then
            let (_, question) = questionList.[currentIndex]

            let answer =
                match question.Type with
                | MultipleChoice ->
                    radioButtons
                    |> List.tryFind (fun radio -> radio.Checked)
                    |> Option.map (fun radio -> radio.Text)
                    |> Option.defaultValue ""

                | Written ->
                    match answerTextBox with
                    | Some textBox -> textBox.Text.Trim()
                    | None -> ""

            if String.IsNullOrWhiteSpace(answer) then
               answers <- Map.remove question.Id answers
            else
               answers <- Map.add question.Id answer answers
    let getUnansweredQuestionNumbers () =
        questionList
        |> List.mapi (fun index (questionId, _) -> (index + 1, questionId))
        |> List.filter (fun (_, questionId) ->
            not (Map.containsKey questionId answers)
        )
        |> List.map fst

    let showQuestion () =
        if totalQuestions > 0 then

            let (_, question) = questionList.[currentIndex]

            counterLabel.Text <-
                sprintf "Question %d of %d"
                    (currentIndex + 1) totalQuestions

            progressBar.Value <- currentIndex + 1

            questionLabel.Text <- question.Text

            answerPanel.Controls.Clear()
            radioButtons <- []
            answerTextBox <- None

            match question.Type with

            | MultipleChoice ->
                question.Choices
                |> List.iteri (fun index choice ->
                    let radio = new RadioButton()
                    radio.Text <- choice
                    radio.Font <- new Font("Arial", 12.0f)
                    radio.AutoSize <- true
                    radio.Location <- Point(20, 20 + index * 40)

                    radio.Checked <-
                        Map.tryFind question.Id answers
                        |> Option.exists (fun answer -> answer = choice)

                    radioButtons <- radio :: radioButtons
                    answerPanel.Controls.Add(radio)
                )

            | Written ->
                let textBox = new TextBox()
                textBox.Multiline <- true
                textBox.Font <- new Font("Arial", 12.0f)
                textBox.Size <- Size(650, 100)
                textBox.Location <- Point(20, 20)

                textBox.Text <-
                    Map.tryFind question.Id answers
                    |> Option.defaultValue ""

                answerTextBox <- Some textBox
                answerPanel.Controls.Add(textBox)

            previousButton.Enabled <- currentIndex > 0
            nextButton.Enabled <- currentIndex < totalQuestions - 1
            submitButton.Visible <- (currentIndex = totalQuestions - 1)


    previousButton.Click.Add(fun _ ->
        saveAnswer ()

        if currentIndex > 0 then
            currentIndex <- currentIndex - 1
            showQuestion ()
    )

    nextButton.Click.Add(fun _ ->
        saveAnswer ()

        if currentIndex < totalQuestions - 1 then
            currentIndex <- currentIndex + 1
            showQuestion ()
    )

    submitButton.Click.Add(fun _ ->
        saveAnswer ()

        let unansweredQuestionNumbers = getUnansweredQuestionNumbers ()

        if not (List.isEmpty unansweredQuestionNumbers) then

            let unansweredNumbers =
                unansweredQuestionNumbers
                |> List.map string
                |> String.concat ", "

            MessageBox.Show(
                sprintf
                    "You haven't answered all questions.\nUnanswered questions: %s\n\nPlease answer them before submitting."
                    unansweredNumbers,
                "Unanswered Questions",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            ) |> ignore

        else

            let result =
                MessageBox.Show(
                    "Are you sure you want to submit your quiz?",
                    "Confirm Submission",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                )

            if result = DialogResult.Yes then
                onSubmit answers
    )

    form.Controls.Add(studentLabel)
    form.Controls.Add(counterLabel)
    form.Controls.Add(progressBar)
    form.Controls.Add(questionLabel)
    form.Controls.Add(answerPanel)
    form.Controls.Add(previousButton)
    form.Controls.Add(nextButton)
    form.Controls.Add(submitButton)

    showQuestion ()

    form
