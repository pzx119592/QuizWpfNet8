using System.Collections.Generic;

namespace QuizWpfNet8
{
    // --- Zadanie 2: Interfejsy i abstrakcja ---
    // Tworzymy kontrakty dla klas quizu, aby oddzielić definicję od implementacji.
    public interface IAnswer
    {
        string Text { get; set; }        // Treść odpowiedzi
        bool IsCorrect { get; set; }     // Czy odpowiedź jest poprawna
    }

    public interface IQuestion<TAnswer>
    {
        string Text { get; set; }              // Treść pytania
        List<TAnswer> Answers { get; }         // Lista odpowiedzi
    }

    public interface IQuiz<TQuestion, TAnswer>
    {
        string Title { get; set; }             // Tytuł quizu
        List<TQuestion> Questions { get; }     // Lista pytań
    }

    // --- Zadanie 1: Programowanie obiektowe ---
    // Klasa odpowiedzi implementuje interfejs IAnswer.
    public class Answer : IAnswer
    {
        public required string Text { get; set; }   // Treść odpowiedzi
        public bool IsCorrect { get; set; }         // Czy odpowiedź jest poprawna
    }

    // --- Zadanie 3: Generyki ---
    // Klasa pytania jest generyczna, dzięki czemu może używać różnych typów odpowiedzi.
    public class Question<TAnswer> : IQuestion<TAnswer>
    {
        public required string Text { get; set; }          // Treść pytania
        public List<TAnswer> Answers { get; set; } = new(); // Lista odpowiedzi
    }

    // --- Zadanie 3: Generyki ---
    // Klasa quizu jest generyczna i obsługuje różne typy pytań i odpowiedzi.
    public class Quiz<TQuestion, TAnswer> : IQuiz<TQuestion, TAnswer>
    {
        public required string Title { get; set; }             // Tytuł quizu
        public List<TQuestion> Questions { get; set; } = new(); // Lista pytań
    }
}

//test