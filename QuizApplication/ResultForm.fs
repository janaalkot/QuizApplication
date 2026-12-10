module ResultForm

open System
open System.Drawing
open System.Drawing.Drawing2D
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
    form.ClientSize <- Size(820, 540)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Theme.Background
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    // Top Header Bar (#2C2A4A)
    let headerBar = new Theme.BufferedPanel()
    headerBar.Location <- Point(0, 0)
    headerBar.Size <- Size(820, 64)
    headerBar.BackColor <- Theme.Dark

    let headerTitle = new Label()
    headerTitle.Text <- "Quiz Results"
    headerTitle.Font <- new Font("Segoe UI", 17.0f, FontStyle.Bold)
    headerTitle.ForeColor <- Color.White
    headerTitle.BackColor <- Color.Transparent
    headerTitle.Size <- Size(820, 64)
    headerTitle.Location <- Point(0, 0)
    headerTitle.TextAlign <- ContentAlignment.MiddleCenter

    headerBar.Controls.Add(headerTitle)

    // Centered Results Card
    let card = Theme.createCardPanel (Point(120, 92)) (Size(580, 412)) 18.0f true

    let studentLabel = new Label()
    studentLabel.Text <- sprintf "Student: %s" studentName
    studentLabel.Font <- Theme.fontSubheading
    studentLabel.ForeColor <- Theme.Secondary
    studentLabel.BackColor <- Color.Transparent
    studentLabel.Size <- Size(520, 30)
    studentLabel.Location <- Point(30, 24)
    studentLabel.TextAlign <- ContentAlignment.MiddleCenter

    let (accentColor, badgeSoftBg) =
        if percentage >= 75.0 then (Theme.Success, Theme.SuccessSoft)
        elif percentage >= 50.0 then (Theme.Warning, Theme.WarningSoft)
        else (Theme.Danger, Theme.DangerSoft)

    // Anti-aliased Circular Score Ring
    let ringPanel = new Theme.BufferedPanel()
    ringPanel.Location <- Point(217, 62)
    ringPanel.Size <- Size(146, 146)
    ringPanel.BackColor <- Theme.Surface

    ringPanel.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias

        let pad = 12.0f
        let arcRect = RectangleF(pad, pad, float32 ringPanel.Width - pad * 2.0f, float32 ringPanel.Height - pad * 2.0f)

        use trackPen = new Pen(Theme.LavenderTrack, 12.0f)
        g.DrawEllipse(trackPen, arcRect)

        let clampedPct = max 0.0 (min 100.0 percentage)
        let sweepAngle = float32 (clampedPct * 3.6)

        if sweepAngle > 0.0f then
            use progressPen = new Pen(accentColor, 12.0f)
            progressPen.StartCap <- LineCap.Round
            progressPen.EndCap <- LineCap.Round
            g.DrawArc(progressPen, arcRect, -90.0f, sweepAngle)

        use pctFont = new Font("Segoe UI", 20.0f, FontStyle.Bold)
        TextRenderer.DrawText(
            g,
            sprintf "%.0f%%" clampedPct,
            pctFont,
            ringPanel.ClientRectangle,
            Theme.Dark,
            TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
        )
    )

    // Feedback Pill Badge
    let feedbackBadge =
        Theme.createPillBadge
            feedback
            badgeSoftBg
            accentColor
            (Point(185, 220))
            (Size(210, 32))

    // Helper for small rounded stat tiles
    let createStatTile (labelText: string) (valueText: string) (location: Point) =
        let tile = new Theme.BufferedPanel()
        tile.Location <- location
        tile.Size <- Size(212, 58)
        tile.BackColor <- Theme.Surface

        tile.Paint.Add(fun e ->
            let g = e.Graphics
            g.SmoothingMode <- SmoothingMode.AntiAlias
            let rect = RectangleF(1.0f, 1.0f, float32 (tile.Width - 3), float32 (tile.Height - 3))
            use path = Theme.createRoundedPath rect 12.0f
            use bgBrush = new SolidBrush(Theme.Background)
            g.FillPath(bgBrush, path)
            use pen = new Pen(Theme.Border, 1.0f)
            g.DrawPath(pen, path)

            let topRect = Rectangle(0, 7, tile.Width, 18)
            let bottomRect = Rectangle(0, 26, tile.Width, 26)
            TextRenderer.DrawText(
                g,
                labelText,
                Theme.fontSmallBold,
                topRect,
                Theme.MutedText,
                TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
            )
            TextRenderer.DrawText(
                g,
                valueText,
                Theme.fontSubheading,
                bottomRect,
                Theme.Dark,
                TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
            )
        )

        tile

    let scoreTile =
        createStatTile "SCORE" (sprintf "%d / %d" score totalMarks) (Point(66, 266))

    let percentTile =
        createStatTile "PERCENTAGE" (sprintf "%.1f%%" percentage) (Point(302, 266))

    // Action Buttons
    let takeNewQuizButton =
        Theme.createPrimaryButton "Take New Quiz" (Size(212, 46)) (Point(66, 344))

    takeNewQuizButton.Click.Add(fun _ ->
        onTakeNewQuiz ()
    )

    let exitButton =
        Theme.createSecondaryButton "Exit" (Size(212, 46)) (Point(302, 344))

    exitButton.Click.Add(fun _ ->
        onExit ()
    )

    card.Controls.Add(studentLabel)
    card.Controls.Add(ringPanel)
    card.Controls.Add(feedbackBadge)
    card.Controls.Add(scoreTile)
    card.Controls.Add(percentTile)
    card.Controls.Add(takeNewQuizButton)
    card.Controls.Add(exitButton)

    form.Controls.Add(headerBar)
    form.Controls.Add(card)
    form.AcceptButton <- takeNewQuizButton

    form
