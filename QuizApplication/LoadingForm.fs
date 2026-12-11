module LoadingForm

open System
open System.IO
open System.Drawing
open System.Media
open System.Windows.Forms

let createLoadingForm (studentName: string) (onComplete: unit -> unit) =

    // Change these filenames if yours are named differently inside the assets folder
    let assetsDir = Path.Combine(AppContext.BaseDirectory, "assets")
    let logoPath = Path.Combine(assetsDir, "avengers_logo.png")
    let soundPath = Path.Combine(assetsDir, "endgame.wav")

    let form = new Form()
    form.Text <- "Loading..."
    form.ClientSize <- Size(820, 520)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Theme.Dark
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    // Top Marvel Red accent strip
    let topStrip = new Panel()
    topStrip.Location <- Point(0, 0)
    topStrip.Size <- Size(820, 8)
    topStrip.BackColor <- Theme.Primary

    // Avengers Logo
    let logoBox = new PictureBox()
    logoBox.Size <- Size(190, 190)
    logoBox.Location <- Point(315, 58)
    logoBox.SizeMode <- PictureBoxSizeMode.Zoom
    logoBox.BackColor <- Color.Transparent

    let mutable logoImage: Image option = None
    if File.Exists(logoPath) then
        try
            let img = Image.FromFile(logoPath)
            logoImage <- Some img
            logoBox.Image <- img
        with _ -> ()

    // Title
    let titleLabel = new Label()
    titleLabel.Text <- "MARVEL QUIZ"
    titleLabel.Font <- Theme.fontTitle
    titleLabel.ForeColor <- Theme.Lavender
    titleLabel.BackColor <- Color.Transparent
    titleLabel.Size <- Size(760, 48)
    titleLabel.Location <- Point(30, 264)
    titleLabel.TextAlign <- ContentAlignment.MiddleCenter

    // Status message
    let statusLabel = new Label()
    statusLabel.Text <- "Assembling the Avengers..."
    statusLabel.Font <- Theme.fontSubheading
    statusLabel.ForeColor <- Color.White
    statusLabel.BackColor <- Color.Transparent
    statusLabel.Size <- Size(760, 32)
    statusLabel.Location <- Point(30, 320)
    statusLabel.TextAlign <- ContentAlignment.MiddleCenter

    // Progress Bar
    let (progressBar, setProgress) =
        Theme.createSmoothProgressBar (Point(160, 376)) (Size(500, 14))
    progressBar.BackColor <- Theme.Dark

    // Percentage text
    let percentLabel = new Label()
    percentLabel.Text <- "0%"
    percentLabel.Font <- Theme.fontBodyBold
    percentLabel.ForeColor <- Theme.Lavender
    percentLabel.BackColor <- Color.Transparent
    percentLabel.Size <- Size(500, 28)
    percentLabel.Location <- Point(160, 400)
    percentLabel.TextAlign <- ContentAlignment.MiddleCenter

    // Play Endgame sound (.wav) if available
    let mutable soundPlayer: SoundPlayer option = None
    if File.Exists(soundPath) then
        try
            let player = new SoundPlayer(soundPath)
            player.Play()
            soundPlayer <- Some player
        with _ -> ()

    // Smooth loading timer (~4 seconds: 100 steps * 40ms)
    let mutable progress = 0
    let timer = new Timer()
    timer.Interval <- 40

    timer.Tick.Add(fun _ ->
        progress <- progress + 1
        setProgress progress 100
        percentLabel.Text <- sprintf "%d%%" progress

        statusLabel.Text <-
            if progress < 35 then
                "Assembling the Avengers..."
            elif progress < 75 then
                sprintf "Preparing mission for %s..." studentName
            else
                "Avengers Assemble!"

        if progress >= 100 then
            timer.Stop()
            onComplete ()
    )

    form.FormClosed.Add(fun _ ->
        timer.Stop()
        timer.Dispose()

        match soundPlayer with
        | Some player ->
            player.Stop()
            player.Dispose()
        | None -> ()

        match logoImage with
        | Some img -> img.Dispose()
        | None -> ()
    )

    form.Controls.Add(topStrip)
    form.Controls.Add(logoBox)
    form.Controls.Add(titleLabel)
    form.Controls.Add(statusLabel)
    form.Controls.Add(progressBar)
    form.Controls.Add(percentLabel)

    form.Shown.Add(fun _ -> timer.Start())

    form