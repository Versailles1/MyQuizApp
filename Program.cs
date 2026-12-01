namespace MyQuizApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question[] questions = new Question[]
            {
                new Question(
                    "What is the capital of Germany?",//Question text
                new string[]{"Paris","Berlin","london","Madrid"},//Answers Array
                1 //CorrectAnswerIndex
                ),
                new Question(
                    "What is 2+2?",//Question text
                new string[]{"3","4","5","6"},//Answers Array
                1 //CorrectAnswerIndex
                ),
                new Question(
                    "Who wrote'Hamlet'",//Question text
                new string[]{"Goethe","Shakespeare","Austen","Dickens"},//Answers Array
                2 //CorrectAnswerIndex
                )


            };
            
            Quiz myQuiz = new Quiz(questions);
            myQuiz.StartQuiz();
            Console.ReadLine();
        }
    }
}
