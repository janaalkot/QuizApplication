module Theme

open System
open System.Drawing
open System.Drawing.Drawing2D
open System.Windows.Forms

// Marvel / Avengers palette: Marvel Red (#E23636), SHIELD Navy (#151B2E), Captain America Blue (#1E3A5F), Iron Man Gold (#F5C542)
let Background = ColorTranslator.FromHtml("#F5F6FA")
let Surface = Color.White
let Lavender = ColorTranslator.FromHtml("#F5C542")       // Iron Man Gold (header accents + answered pills)
let LavenderSoft = ColorTranslator.FromHtml("#FDECEC")   // Soft Marvel Red tint (selected choice + badges)
let LavenderTrack = ColorTranslator.FromHtml("#E2E8F0")  // Steel Silver (progress track + dividers)
let Border = ColorTranslator.FromHtml("#CBD5E1")         // Cool Shield Border
let Primary = ColorTranslator.FromHtml("#E23636")        // Marvel Red (main buttons + active border)
let PrimaryHover = ColorTranslator.FromHtml("#B71C1C")   // Deep Crimson hover
let Secondary = ColorTranslator.FromHtml("#1E3A5F")      // SHIELD / Captain America Blue
let Dark = ColorTranslator.FromHtml("#151B2E")           // Midnight Avengers Navy (header + main text)
let MutedText = ColorTranslator.FromHtml("#5B6478")      // Steel Grey
let DisabledBg = ColorTranslator.FromHtml("#E2E6EF")
let DisabledText = ColorTranslator.FromHtml("#94A3B8")

let Success = ColorTranslator.FromHtml("#10B981")
let SuccessHover = ColorTranslator.FromHtml("#059669")
let SuccessSoft = ColorTranslator.FromHtml("#ECFDF5")
let Warning = ColorTranslator.FromHtml("#F59E0B")
let WarningSoft = ColorTranslator.FromHtml("#FFFBEB")
let Danger = ColorTranslator.FromHtml("#EF4444")
let DangerSoft = ColorTranslator.FromHtml("#FEF2F2")

let fontTitle = new Font("Segoe UI", 23.0f, FontStyle.Bold)
let fontHeading = new Font("Segoe UI", 15.0f, FontStyle.Bold)
let fontSubheading = new Font("Segoe UI", 12.0f, FontStyle.Bold)
let fontBody = new Font("Segoe UI", 11.0f, FontStyle.Regular)
let fontBodyBold = new Font("Segoe UI", 11.0f, FontStyle.Bold)
let fontSmall = new Font("Segoe UI", 9.5f, FontStyle.Regular)
let fontSmallBold = new Font("Segoe UI", 9.5f, FontStyle.Bold)
let fontButton = new Font("Segoe UI", 10.5f, FontStyle.Bold)

let createRoundedPath (rect: RectangleF) (radius: float32) : GraphicsPath =
    let path = new GraphicsPath()
    let diameter = min (radius * 2.0f) (min rect.Width rect.Height)

    if diameter <= 0.0f then
        path.AddRectangle(rect)
    else
        let mutable arc = RectangleF(rect.X, rect.Y, diameter, diameter)
        path.AddArc(arc, 180.0f, 90.0f)
        arc.X <- rect.Right - diameter
        path.AddArc(arc, 270.0f, 90.0f)
        arc.Y <- rect.Bottom - diameter
        path.AddArc(arc, 0.0f, 90.0f)
        arc.X <- rect.Left
        path.AddArc(arc, 90.0f, 90.0f)
        path.CloseFigure()

    path

type BufferedPanel() as this =
    inherit Panel()
    do
        this.DoubleBuffered <- true
        this.ResizeRedraw <- true

type RoundedButton(bgColor: Color, hoverColor: Color, fgColor: Color, ?borderColor: Color, ?radius: float32) as this =
    inherit Button()

    let cornerRadius = defaultArg radius 10.0f
    let mutable isHovered = false
    let mutable isPressed = false

    do
        this.FlatStyle <- FlatStyle.Flat
        this.FlatAppearance.BorderSize <- 0
        this.BackColor <- Color.Transparent
        this.Font <- fontButton
        this.Cursor <- Cursors.Hand
        this.DoubleBuffered <- true

        this.MouseEnter.Add(fun _ ->
            isHovered <- true
            this.Invalidate()
        )
        this.MouseLeave.Add(fun _ ->
            isHovered <- false
            isPressed <- false
            this.Invalidate()
        )
        this.MouseDown.Add(fun _ ->
            isPressed <- true
            this.Invalidate()
        )
        this.MouseUp.Add(fun _ ->
            isPressed <- false
            this.Invalidate()
        )

    override _.OnPaint(e: PaintEventArgs) =
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias

        let parentBg =
            if isNull this.Parent then Background else this.Parent.BackColor

        use clearBrush = new SolidBrush(parentBg)
        g.FillRectangle(clearBrush, this.ClientRectangle)

        let fillColor =
            if not this.Enabled then DisabledBg
            elif isPressed then
                if borderColor.IsSome then Lavender else hoverColor
            elif isHovered then hoverColor
            else bgColor

        let textColor =
            if not this.Enabled then DisabledText
            else fgColor

        let rect = RectangleF(1.0f, 1.0f, float32 (this.Width - 2), float32 (this.Height - 2))
        use path = createRoundedPath rect cornerRadius
        use fillBrush = new SolidBrush(fillColor)
        g.FillPath(fillBrush, path)

        match borderColor with
        | Some bColor when this.Enabled ->
            let penColor = if isHovered || isPressed then hoverColor else bColor
            use pen = new Pen(penColor, 1.5f)
            g.DrawPath(pen, path)
        | _ -> ()

        TextRenderer.DrawText(
            g,
            this.Text,
            this.Font,
            this.ClientRectangle,
            textColor,
            TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter ||| TextFormatFlags.EndEllipsis
        )

let createPrimaryButton (text: string) (size: Size) (location: Point) =
    let btn = new RoundedButton(Primary, PrimaryHover, Color.White)
    btn.Text <- text
    btn.Size <- size
    btn.Location <- location
    btn

let createSuccessButton (text: string) (size: Size) (location: Point) =
    let btn = new RoundedButton(Success, SuccessHover, Color.White)
    btn.Text <- text
    btn.Size <- size
    btn.Location <- location
    btn

let createSecondaryButton (text: string) (size: Size) (location: Point) =
    let btn = new RoundedButton(Surface, LavenderSoft, Secondary, Border)
    btn.Text <- text
    btn.Size <- size
    btn.Location <- location
    btn

let createCardPanel (location: Point) (size: Size) (radius: float32) (showTopAccent: bool) =
    let panel = new BufferedPanel()
    panel.Location <- location
    panel.Size <- size
    panel.BackColor <- Surface

    panel.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias

        let parentBg =
            if isNull panel.Parent then Background else panel.Parent.BackColor

        use clearBrush = new SolidBrush(parentBg)
        g.FillRectangle(clearBrush, panel.ClientRectangle)

        let rect = RectangleF(1.0f, 1.0f, float32 (panel.Width - 3), float32 (panel.Height - 3))
        use cardPath = createRoundedPath rect radius
        use surfaceBrush = new SolidBrush(Surface)
        g.FillPath(surfaceBrush, cardPath)

        if showTopAccent then
            let oldClip = g.Clip
            g.SetClip(cardPath)
            let accentRect = RectangleF(0.0f, 0.0f, float32 panel.Width, 8.0f)
            use accentBrush = new LinearGradientBrush(accentRect, Secondary, Lavender, LinearGradientMode.Horizontal)
            g.FillRectangle(accentBrush, accentRect)
            g.Clip <- oldClip

        use borderPen = new Pen(Border, 1.25f)
        g.DrawPath(borderPen, cardPath)
    )

    panel

let createPillBadge (text: string) (bgColor: Color) (fgColor: Color) (location: Point) (size: Size) =
    let panel = new BufferedPanel()
    panel.Location <- location
    panel.Size <- size
    panel.BackColor <- Color.Transparent

    panel.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias

        let rect = RectangleF(0.5f, 0.5f, float32 (panel.Width - 2), float32 (panel.Height - 2))
        let radius = rect.Height / 2.0f
        use path = createRoundedPath rect radius
        use brush = new SolidBrush(bgColor)
        g.FillPath(brush, path)

        TextRenderer.DrawText(
            g,
            text,
            fontSmallBold,
            panel.ClientRectangle,
            fgColor,
            TextFormatFlags.HorizontalCenter ||| TextFormatFlags.VerticalCenter
        )
    )

    panel

let createSmoothProgressBar (location: Point) (size: Size) =
    let mutable currentVal = 0
    let mutable maxVal = 1

    let panel = new BufferedPanel()
    panel.Location <- location
    panel.Size <- size
    panel.BackColor <- Background

    panel.Paint.Add(fun e ->
        let g = e.Graphics
        g.SmoothingMode <- SmoothingMode.AntiAlias

        let trackRect = RectangleF(0.0f, 0.0f, float32 (panel.Width - 1), float32 (panel.Height - 1))
        let radius = trackRect.Height / 2.0f
        use trackPath = createRoundedPath trackRect radius
        use trackBrush = new SolidBrush(LavenderTrack)
        g.FillPath(trackBrush, trackPath)

        let ratio =
            if maxVal <= 0 then 0.0f
            else max 0.0f (min 1.0f (float32 currentVal / float32 maxVal))

        if ratio > 0.0f then
            let fillWidth = max trackRect.Height (trackRect.Width * ratio)
            let fillRect = RectangleF(0.0f, 0.0f, min trackRect.Width fillWidth, trackRect.Height)
            use fillPath = createRoundedPath fillRect radius
            use fillBrush = new LinearGradientBrush(fillRect, Primary, Secondary, LinearGradientMode.Horizontal)
            g.FillPath(fillBrush, fillPath)
    )

    let setProgress value maximum =
        currentVal <- value
        maxVal <- max 1 maximum
        panel.Invalidate()

    (panel, setProgress)
