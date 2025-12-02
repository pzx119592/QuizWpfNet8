using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace QuizWpfNet8
{
    public partial class MainWindow : Window
    {
        // Zadanie 1 + 3: OOP + generyki
        private Quiz<Question<Answer>, Answer>? _quiz;
        private Question<Answer>? _currentQuestion;

        public MainWindow()
        {
            InitializeComponent();
            LoadSampleQuiz();   // Zadanie 1 + 3: Tworzenie obiektów quizu
            BindToUi();         // Zadanie 4: Powiązanie danych z interfejsem WPF
            HookEvents();       // Zadanie 4: Obsługa zdarzeń w WPF
        }

        private void LoadSampleQuiz()
        {
            // Zadanie 1: Programowanie obiektowe - tworzenie odpowiedzi
            var a1 = new Answer { Text = "Paryż", IsCorrect = true };
            var a2 = new Answer { Text = "Lyon", IsCorrect = false };
            var a3 = new Answer { Text = "Marsylia", IsCorrect = false };

            // Zadanie 3: Generyki - pytanie z listą odpowiedzi
            _currentQuestion = new Question<Answer> { Text = "Stolica Francji?" };
            _currentQuestion.Answers.Add(a1);
            _currentQuestion.Answers.Add(a2);
            _currentQuestion.Answers.Add(a3);

            // Zadanie 3: Generyki - quiz z pytaniami
            _quiz = new Quiz<Question<Answer>, Answer> { Title = "Geografia – podstawy" };
            _quiz.Questions.Add(_currentQuestion);
        }

        private void BindToUi()
        {
            // Zadanie 4: WPF - powiązanie danych z interfejsem
            if (_quiz == null || _currentQuestion == null) return;

            QuizTitleText.Text = _quiz.Title;
            QuestionText.Text = _currentQuestion.Text;
            AnswersList.ItemsSource = _currentQuestion.Answers;
            AnswersList.DisplayMemberPath = "Text";
        }

        private void HookEvents()
        {
            // Zadanie 4: WPF - obsługa zdarzeń
            AnswersList.SelectionChanged += AnswersList_SelectionChanged;
        }

        private void AnswersList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selected = AnswersList.SelectedItem as Answer;
            if (selected == null)
            {
                ResultText.Text = string.Empty;
                return;
            }

            // Zadanie 4: WPF - logika reakcji na wybór odpowiedzi
            ResultText.Text = selected.IsCorrect ? "Poprawna odpowiedź!" : "Niepoprawna odpowiedź.";
            ResultText.Foreground = selected.IsCorrect
                ? System.Windows.Media.Brushes.DarkGreen
                : System.Windows.Media.Brushes.Firebrick;
        }
    }
}