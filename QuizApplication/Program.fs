
open System
open System.Windows.Forms

[<EntryPoint>]
let main _ =

    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let mutable startForm: Form = null

    startForm <-
        StartForm.createStartForm (fun studentName ->

            let quizForm =
                MainForm.createMainForm
                    studentName
                    QuizData.questions
                    (fun answers ->

                        let score =
                            QuizLogic.calculateScore QuizData.questions answers

                        let totalMarks =
                            QuizLogic.calculateTotalMarks QuizData.questions

                        let percentage =
                            QuizLogic.calculatePercentage score totalMarks

                        let feedback =
                            QuizLogic.getFeedback percentage

                        MessageBox.Show(
                            sprintf
                                "Student: %s\nScore: %d / %d\nPercentage: %.1f%%\n%s"
                                studentName
                                score
                                totalMarks
                                percentage
                                feedback,
                            "Quiz Results"
                        ) |> ignore
                    )

            quizForm.FormClosed.Add(fun _ ->
                Application.Exit()
            )

            startForm.Hide()
            quizForm.Show()
        )

    Application.Run(startForm)

    0
