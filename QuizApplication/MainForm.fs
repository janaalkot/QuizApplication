module MainForm

open System
open System.Drawing
open System.Drawing.Drawing2D
open System.Windows.Forms
open Question

let createMainForm
    (studentName: string)
    (questions: Map<int, Question>)
    (onSubmit: Map<int, string> -> unit) =

    let questionList = questions |> Map.toList
    let totalQuestions = questionList.Length
    let totalMarks = QuizLogic.calculateTotalMarks questions

    let mutable currentIndex = 0
    let mutable answers: Map<int, string> = Map.empty
    let mutable selectedChoice: string option = None
    let mutable answerTextBox: TextBox option = None
    let mutable choiceCards: (string * Theme.BufferedPanel) list = []
    let mutable navPills: (int * Theme.BufferedPanel) list = []

    let form = new Form()
    form.Text <- "Quiz Application"
    form.ClientSize <- Size(860, 620)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Theme.Background
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    // Top Header Bar (#2C2A4A)
    let headerBar = new Theme.BufferedPanel()
    headerBar.Location <- Point(0, 0)
    headerBar.Size <- Size(860, 64)
    headerBar.BackColor <- Theme.Dark

    let studentPrefix = new Label()
    studentPrefix.Text <- "STUDENT"
    studentPrefix.Font <- Theme.fontSmallBold
    studentPrefix.ForeColor <- Theme.Lavender
    studentPrefix.BackColor <- Color.Transparent
    studentPrefix.AutoSize <- true
    studentPrefix.Location <- Point(40, 12)

    let studentLabel = new Label()
    studentLabel.Text <- studentName
    studentLabel.Font <- Theme.fontSubheading
    studentLabel.ForeColor <- Color.White
    studentLabel.BackColor <- Color.Transparent
    studentLabel.AutoSize <- true
    studentLabel.Location <- Point(39, 30)

    let counterLabel = new Label()
    counterLabel.Font <- Theme.fontBodyBold
    counterLabel.ForeColor <- Color.White
    counterLabel.BackColor <- Color.Transparent
    counterLabel.Size <- Size(170, 28)
    counterLabel.Location <- Point(545, 18)
    counterLabel.TextAlign <- ContentAlignment.MiddleRight

    let mutable currentMarksText = ""
    let marksBadge = new Theme.BufferedPanel()
    marksBadge.Location <- Point(728, 17)
    marksBadge.Size <- Size(92, 30)
    marksBadge.BackColor <- Color.Transparent
    marksBadge.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias
        let rect = RectangleF(0.5f, 0.5f, float32 (marksBadge.Width - 2), float32 (marksBadge.Height - 2))
        use path = Theme.createRoundedPath rect (rect.Height / 2.0f)
        use brush = new SolidBrush(Theme.Secondary)
        g.FillPath(brush, path)
        TextRenderer.DrawText(
            g,
            currentMarksText,
            Theme.fontSmallBold,
            marksBadge.ClientRectangle,
            Theme.Lavender,
            TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
        )
    )

    headerBar.Controls.Add(studentPrefix)
    headerBar.Controls.Add(studentLabel)
    headerBar.Controls.Add(counterLabel)
    headerBar.Controls.Add(marksBadge)

    // Smooth Progress Bar
    let (progressBar, setProgress) =
        Theme.createSmoothProgressBar (Point(40, 82)) (Size(780, 10))

    // Question Navigator Pills Row
    let navFlow = new FlowLayoutPanel()
    navFlow.Location <- Point(37, 102)
    navFlow.Size <- Size(786, 40)
    navFlow.BackColor <- Theme.Background
    navFlow.WrapContents <- false
    navFlow.AutoScroll <- true

    // Main Question Card
    let questionCard =
        Theme.createCardPanel (Point(40, 150)) (Size(780, 376)) 16.0f false

    let mutable currentTypeText = ""
    let typeBadge = new Theme.BufferedPanel()
    typeBadge.Location <- Point(28, 22)
    typeBadge.Size <- Size(134, 26)
    typeBadge.BackColor <- Color.Transparent
    typeBadge.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias
        let rect = RectangleF(0.5f, 0.5f, float32 (typeBadge.Width - 2), float32 (typeBadge.Height - 2))
        use path = Theme.createRoundedPath rect (rect.Height / 2.0f)
        use brush = new SolidBrush(Theme.LavenderSoft)
        g.FillPath(brush, path)
        TextRenderer.DrawText(
            g,
            currentTypeText,
            Theme.fontSmallBold,
            typeBadge.ClientRectangle,
            Theme.Secondary,
            TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
        )
    )

    let questionLabel = new Label()
    questionLabel.Font <- Theme.fontHeading
    questionLabel.ForeColor <- Theme.Dark
    questionLabel.BackColor <- Color.Transparent
    questionLabel.Location <- Point(28, 56)
    questionLabel.Size <- Size(724, 62)

    let divider = new Panel()
    divider.Location <- Point(28, 124)
    divider.Size <- Size(724, 1)
    divider.BackColor <- Theme.LavenderTrack

    let answerPanel = new Panel()
    answerPanel.Location <- Point(28, 138)
    answerPanel.Size <- Size(724, 218)
    answerPanel.BackColor <- Theme.Surface
    answerPanel.AutoScroll <- true

    questionCard.Controls.Add(typeBadge)
    questionCard.Controls.Add(questionLabel)
    questionCard.Controls.Add(divider)
    questionCard.Controls.Add(answerPanel)

    // Footer Navigation Buttons
    let previousButton =
        Theme.createSecondaryButton "← Previous" (Size(135, 44)) (Point(40, 548))

    let nextButton =
        Theme.createPrimaryButton "Next →" (Size(135, 44)) (Point(685, 548))

    let submitButton =
        Theme.createSuccessButton "Submit Quiz" (Size(155, 44)) (Point(665, 548))

    // Live score tracker shown between Previous and Next buttons
    let scoreLabel = new Label()
    scoreLabel.Font <- Theme.fontBodyBold
    scoreLabel.ForeColor <- Theme.Secondary
    scoreLabel.BackColor <- Color.Transparent
    scoreLabel.Size <- Size(460, 44)
    scoreLabel.Location <- Point(190, 548)
    scoreLabel.TextAlign <- ContentAlignment.MiddleCenter

    let refreshScore () =
        let currentScore = QuizLogic.calculateScore questions answers
        scoreLabel.Text <-
            sprintf "Answered %d / %d   •   Score: %d / %d"
                answers.Count
                totalQuestions
                currentScore
                totalMarks

    let refreshNavPills () =
        navPills |> List.iter (fun (_, pill) -> pill.Invalidate())

    let saveAnswer () =
        if totalQuestions > 0 then
            let (_, question) = questionList.[currentIndex]

            let answer =
                match question.Type with
                | MultipleChoice ->
                    selectedChoice |> Option.defaultValue ""
                | Written ->
                    match answerTextBox with
                    | Some textBox -> textBox.Text.Trim()
                    | None -> ""

            if String.IsNullOrWhiteSpace(answer) then
                answers <- Map.remove question.Id answers
            else
                answers <- Map.add question.Id answer answers

            refreshNavPills ()
            refreshScore ()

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
                sprintf "Question %d of %d" (currentIndex + 1) totalQuestions

            currentMarksText <-
                if question.Marks = 1 then "1 Mark" else sprintf "%d Marks" question.Marks
            marksBadge.Invalidate()

            currentTypeText <-
                match question.Type with
                | MultipleChoice -> "Multiple Choice"
                | Written -> "Written Answer"
            typeBadge.Invalidate()

            setProgress (currentIndex + 1) totalQuestions
            questionLabel.Text <- question.Text

            answerPanel.Controls.Clear()
            choiceCards <- []
            selectedChoice <- None
            answerTextBox <- None

            match question.Type with
            | MultipleChoice ->
                selectedChoice <- Map.tryFind question.Id answers

                question.Choices
                |> List.iteri (fun index choice ->
                    let mutable isHovered = false
                    let card = new Theme.BufferedPanel()
                    card.Location <- Point(0, index * 54)
                    card.Size <- Size(700, 46)
                    card.BackColor <- Theme.Surface
                    card.Cursor <- Cursors.Hand

                    card.Paint.Add(fun e ->
                        let g = e.Graphics
                        g.SmoothingMode <- SmoothingMode.AntiAlias

                        let isSelected = selectedChoice = Some choice
                        let fillColor =
                            if isSelected then Theme.LavenderSoft
                            elif isHovered then Theme.Background
                            else ColorTranslator.FromHtml("#FCFBFF")

                        let borderColor =
                            if isSelected then Theme.Primary
                            elif isHovered then Theme.Lavender
                            else Theme.Border

                        let borderWidth = if isSelected then 2.0f else 1.25f

                        let rect = RectangleF(1.0f, 1.0f, float32 (card.Width - 3), float32 (card.Height - 3))
                        use path = Theme.createRoundedPath rect 10.0f
                        use bgBrush = new SolidBrush(fillColor)
                        g.FillPath(bgBrush, path)
                        use pen = new Pen(borderColor, borderWidth)
                        g.DrawPath(pen, path)

                        // Custom radio circle
                        let circleRect = RectangleF(16.0f, 13.0f, 20.0f, 20.0f)
                        let ringColor = if isSelected then Theme.Primary else Theme.Border
                        use ringPen = new Pen(ringColor, 2.0f)
                        g.DrawEllipse(ringPen, circleRect)

                        if isSelected then
                            let dotRect = RectangleF(21.0f, 18.0f, 10.0f, 10.0f)
                            use dotBrush = new SolidBrush(Theme.Primary)
                            g.FillEllipse(dotBrush, dotRect)

                        let textRect = Rectangle(48, 0, card.Width - 62, card.Height)
                        let textFont = if isSelected then Theme.fontBodyBold else Theme.fontBody
                        TextRenderer.DrawText(
                            g,
                            choice,
                            textFont,
                            textRect,
                            Theme.Dark,
                            TextFormatFlags.Left ||| TextFormatFlags.VerticalCenter ||| TextFormatFlags.EndEllipsis
                        )
                    )

                    card.MouseEnter.Add(fun _ ->
                        isHovered <- true
                        card.Invalidate()
                    )
                    card.MouseLeave.Add(fun _ ->
                        isHovered <- false
                        card.Invalidate()
                    )
                    card.Click.Add(fun _ ->
                        selectedChoice <- Some choice
                        answers <- Map.add question.Id choice answers
                        choiceCards |> List.iter (fun (_, c) -> c.Invalidate())
                        refreshNavPills ()
                        refreshScore ()
                    )

                    choiceCards <- (choice, card) :: choiceCards
                    answerPanel.Controls.Add(card)
                )

            | Written ->
                let mutable isFocused = false
                let inputBox = new Theme.BufferedPanel()
                inputBox.Location <- Point(0, 8)
                inputBox.Size <- Size(700, 146)
                inputBox.BackColor <- Theme.Surface

                inputBox.Paint.Add(fun e ->
                    let g = e.Graphics
                    g.SmoothingMode <- SmoothingMode.AntiAlias
                    let rect = RectangleF(1.0f, 1.0f, float32 (inputBox.Width - 3), float32 (inputBox.Height - 3))
                    use path = Theme.createRoundedPath rect 12.0f
                    use bgBrush = new SolidBrush(ColorTranslator.FromHtml("#FCFBFF"))
                    g.FillPath(bgBrush, path)
                    let borderColor = if isFocused then Theme.Primary else Theme.Border
                    let borderWidth = if isFocused then 2.0f else 1.25f
                    use pen = new Pen(borderColor, borderWidth)
                    g.DrawPath(pen, path)
                )

                let textBox = new TextBox()
                textBox.Multiline <- true
                textBox.BorderStyle <- BorderStyle.None
                textBox.Font <- Theme.fontBody
                textBox.ForeColor <- Theme.Dark
                textBox.BackColor <- ColorTranslator.FromHtml("#FCFBFF")
                textBox.PlaceholderText <- "Type your answer here..."
                textBox.Size <- Size(672, 120)
                textBox.Location <- Point(14, 13)
                textBox.ScrollBars <- ScrollBars.Vertical

                textBox.Text <-
                    Map.tryFind question.Id answers
                    |> Option.defaultValue ""

                textBox.Enter.Add(fun _ ->
                    isFocused <- true
                    inputBox.Invalidate()
                )
                textBox.Leave.Add(fun _ ->
                    isFocused <- false
                    inputBox.Invalidate()
                    refreshScore ()
                )
                textBox.TextChanged.Add(fun _ ->
                    let currentText = textBox.Text.Trim()
                    if String.IsNullOrWhiteSpace(currentText) then
                        answers <- Map.remove question.Id answers
                    else
                        answers <- Map.add question.Id currentText answers
                    refreshNavPills ()
                )

                inputBox.Click.Add(fun _ -> textBox.Focus() |> ignore)
                inputBox.Controls.Add(textBox)

                answerTextBox <- Some textBox
                answerPanel.Controls.Add(inputBox)

            previousButton.Enabled <- currentIndex > 0
            nextButton.Visible <- currentIndex < totalQuestions - 1
            submitButton.Visible <- (currentIndex = totalQuestions - 1)
            refreshNavPills ()

    // Build clickable question navigator pills
    questionList
    |> List.iteri (fun index (questionId, _) ->
        let mutable isHovered = false
        let pill = new Theme.BufferedPanel()
        pill.Size <- Size(34, 30)
        pill.Margin <- Padding(3, 4, 5, 4)
        pill.BackColor <- Theme.Background
        pill.Cursor <- Cursors.Hand

        pill.Paint.Add(fun e ->
            let g = e.Graphics
            g.SmoothingMode <- SmoothingMode.AntiAlias
            let isCurrent = index = currentIndex
            let isAnswered = Map.containsKey questionId answers

            let fillColor =
                if isCurrent then Theme.Secondary
                elif isAnswered then Theme.Lavender
                elif isHovered then Theme.LavenderSoft
                else Theme.Surface

            let textColor =
                if isCurrent then Color.White
                elif isAnswered then Theme.Dark
                else Theme.MutedText

            let borderColor =
                if isCurrent then Theme.Dark
                elif isAnswered then Theme.Primary
                else Theme.Border

            let rect = RectangleF(1.0f, 1.0f, float32 (pill.Width - 3), float32 (pill.Height - 3))
            use path = Theme.createRoundedPath rect 8.0f
            use brush = new SolidBrush(fillColor)
            g.FillPath(brush, path)
            use pen = new Pen(borderColor, if isCurrent then 1.5f else 1.0f)
            g.DrawPath(pen, path)

            TextRenderer.DrawText(
                g,
                string (index + 1),
                Theme.fontSmallBold,
                pill.ClientRectangle,
                textColor,
                TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
            )
        )

        pill.MouseEnter.Add(fun _ ->
            isHovered <- true
            pill.Invalidate()
        )
        pill.MouseLeave.Add(fun _ ->
            isHovered <- false
            pill.Invalidate()
        )
        pill.Click.Add(fun _ ->
            if index <> currentIndex then
                saveAnswer ()
                currentIndex <- index
                showQuestion ()
        )

        navPills <- (index, pill) :: navPills
        navFlow.Controls.Add(pill)
    )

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

    form.Controls.Add(headerBar)
    form.Controls.Add(progressBar)
    form.Controls.Add(navFlow)
    form.Controls.Add(questionCard)
    form.Controls.Add(previousButton)
    form.Controls.Add(nextButton)
    form.Controls.Add(submitButton)
    form.Controls.Add(scoreLabel)

    showQuestion ()
    refreshScore ()

    form
