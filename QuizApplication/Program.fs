open System
open System.Windows.Forms

[<STAThread>]
[<EntryPoint>]
let main _ =

    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let context = new ApplicationContext()

    let switchToForm (nextForm: Form) =
        let previousForm = context.MainForm
        context.MainForm <- nextForm
        nextForm.Show()

        if not (isNull previousForm) then
            previousForm.Close()
            previousForm.Dispose()

    let totalQuestions = QuizData.questions.Count
    let totalMarks = QuizLogic.calculateTotalMarks QuizData.questions

    let rec showStartForm () =
        let startForm =
            StartForm.createStartForm totalQuestions totalMarks (fun studentName ->
                showLoadingForm studentName
            )

        switchToForm startForm

    and showLoadingForm (studentName: string) =
        let loadingForm =
            LoadingForm.createLoadingForm studentName (fun () ->
                showMainForm studentName
            )

        switchToForm loadingForm

    and showMainForm (studentName: string) =
        let quizForm =
            MainForm.createMainForm
                studentName
                QuizData.questions
                (fun answers ->
                    let score = QuizLogic.calculateScore QuizData.questions answers
                    let percentage = QuizLogic.calculatePercentage score totalMarks
                    let feedback = QuizLogic.getFeedback percentage

                    showResultForm studentName score totalMarks percentage feedback
                )

        switchToForm quizForm

    and showResultForm studentName score totalMarks percentage feedback =
        let resultForm =
            ResultForm.createResultForm
                studentName
                score
                totalMarks
                percentage
                feedback
                (fun () -> showStartForm ())
                (fun () -> Application.Exit())

        switchToForm resultForm

    showStartForm ()
    Application.Run(context)

    0
