module StartForm

open System
open System.Drawing
open System.Drawing.Drawing2D
open System.Windows.Forms

let createStartForm (questionCount: int) (totalMarks: int) (onStart: string -> unit) =

    let form = new Form()
    form.Text <- "Quiz Application"
    form.ClientSize <- Size(820, 520)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Theme.Background
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    let card = Theme.createCardPanel (Point(160, 68)) (Size(500, 384)) 18.0f true

    let summaryText =
        sprintf "%d Questions  •  %d Total Marks" questionCount totalMarks

    let infoBadge =
        Theme.createPillBadge
            summaryText
            Theme.LavenderSoft
            Theme.Secondary
            (Point(130, 38))
            (Size(240, 30))

    let title = new Label()
    title.Text <- "Quiz Application"
    title.Font <- Theme.fontTitle
    title.ForeColor <- Theme.Dark
    title.BackColor <- Color.Transparent
    title.Size <- Size(440, 48)
    title.Location <- Point(30, 82)
    title.TextAlign <- ContentAlignment.MiddleCenter

    let welcome = new Label()
    welcome.Text <- "Welcome! Ready to test your knowledge?"
    welcome.Font <- Theme.fontBody
    welcome.ForeColor <- Theme.MutedText
    welcome.BackColor <- Color.Transparent
    welcome.Size <- Size(440, 28)
    welcome.Location <- Point(30, 132)
    welcome.TextAlign <- ContentAlignment.MiddleCenter

    let nameLabel = new Label()
    nameLabel.Text <- "Student Name"
    nameLabel.Font <- Theme.fontSmallBold
    nameLabel.ForeColor <- Theme.Secondary
    nameLabel.BackColor <- Color.Transparent
    nameLabel.AutoSize <- true
    nameLabel.Location <- Point(60, 188)

    let mutable isNameFocused = false

    let inputContainer = new Theme.BufferedPanel()
    inputContainer.Location <- Point(60, 214)
    inputContainer.Size <- Size(380, 46)
    inputContainer.BackColor <- Theme.Surface

    inputContainer.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias
        let rect = RectangleF(1.0f, 1.0f, float32 (inputContainer.Width - 3), float32 (inputContainer.Height - 3))
        use path = Theme.createRoundedPath rect 10.0f
        use bgBrush = new SolidBrush(Theme.Surface)
        g.FillPath(bgBrush, path)
        let borderColor = if isNameFocused then Theme.Primary else Theme.Border
        let borderWidth = if isNameFocused then 2.0f else 1.25f
        use pen = new Pen(borderColor, borderWidth)
        g.DrawPath(pen, path)
    )

    let nameTextBox = new TextBox()
    nameTextBox.BorderStyle <- BorderStyle.None
    nameTextBox.Font <- Theme.fontBody
    nameTextBox.ForeColor <- Theme.Dark
    nameTextBox.BackColor <- Theme.Surface
    nameTextBox.PlaceholderText <- "Enter your name..."
    nameTextBox.Location <- Point(14, 12)
    nameTextBox.Size <- Size(352, 24)

    nameTextBox.Enter.Add(fun _ ->
        isNameFocused <- true
        inputContainer.Invalidate()
    )
    nameTextBox.Leave.Add(fun _ ->
        isNameFocused <- false
        inputContainer.Invalidate()
    )

    inputContainer.Click.Add(fun _ -> nameTextBox.Focus() |> ignore)
    inputContainer.Controls.Add(nameTextBox)

    let startButton =
        Theme.createPrimaryButton "Start Quiz" (Size(380, 48)) (Point(60, 290))

    startButton.Click.Add(fun _ ->
        let studentName = nameTextBox.Text.Trim()

        if String.IsNullOrWhiteSpace(studentName) then
            MessageBox.Show(
                "Please enter your name.",
                "Name Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            ) |> ignore
            nameTextBox.Focus() |> ignore
        else
            onStart studentName
    )

    card.Controls.Add(infoBadge)
    card.Controls.Add(title)
    card.Controls.Add(welcome)
    card.Controls.Add(nameLabel)
    card.Controls.Add(inputContainer)
    card.Controls.Add(startButton)

    form.Controls.Add(card)
    form.AcceptButton <- startButton
    form.Shown.Add(fun _ -> nameTextBox.Focus() |> ignore)

    form
