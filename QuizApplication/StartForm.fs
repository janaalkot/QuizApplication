
module StartForm

open System
open System.Drawing
open System.Windows.Forms

let createStartForm (onStart: string -> unit) =

    let form = new Form()
    form.Text <- "Quiz Application"
    form.Size <- Size(800, 500)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Color.White
    form.FormBorderStyle <- FormBorderStyle.FixedSingle
    form.MaximizeBox <- false

    let title = new Label()
    title.Text <- "Quiz Application"
    title.Font <- new Font("Arial", 26.0f, FontStyle.Bold)
    title.AutoSize <- true
    title.Location <- Point(230, 80)

    let welcome = new Label()
    welcome.Text <- "Welcome! Ready to test your knowledge?"
    welcome.Font <- new Font("Arial", 12.0f)
    welcome.AutoSize <- true
    welcome.Location <- Point(210, 150)

    let nameLabel = new Label()
    nameLabel.Text <- "Enter your name:"
    nameLabel.Font <- new Font("Arial", 11.0f)
    nameLabel.AutoSize <- true
    nameLabel.Location <- Point(230, 220)

    let nameTextBox = new TextBox()
    nameTextBox.Font <- new Font("Arial", 12.0f)
    nameTextBox.Size <- Size(300, 30)
    nameTextBox.Location <- Point(230, 250)

    let startButton = new Button()
    startButton.Text <- "Start Quiz"
    startButton.Font <- new Font("Arial", 12.0f, FontStyle.Bold)
    startButton.Size <- Size(150, 45)
    startButton.Location <- Point(305, 320)

    startButton.Click.Add(fun _ ->
        let studentName = nameTextBox.Text.Trim()

        if String.IsNullOrWhiteSpace(studentName) then
            MessageBox.Show(
                "Please enter your name.",
                "Name Required",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            ) |> ignore
        else
            onStart studentName
    )

    form.Controls.Add(title)
    form.Controls.Add(welcome)
    form.Controls.Add(nameLabel)
    form.Controls.Add(nameTextBox)
    form.Controls.Add(startButton)

    form.AcceptButton <- startButton

    form
