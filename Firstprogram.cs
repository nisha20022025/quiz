using System;
using System.Collections.Generic;
public class Questions{
    public string question;
    public string [] options;
    public char correctOption;
    public Questions(string question,string[]options,char correctOption){
        this.question=question;
        this.options=options;
        this.correctOption=correctOption;
    }
}
public class Test{
    static void Main(){
        string[]option1={"A. Anders Heijsberg","B. James Gosling","C. TimBerners Lee","D. Guido Van Rossum"};
        string[]option2={"A. C#" ,"B. FSharp","C. J++", "D. Pearl"};
        string[]option3={"A. Start()","B. Execute()","C. Main()","D. Run()"};
        string[]option4={"A. new","B. create","C. make","D. build"};
        string[]option5={"A. #","B. //","C. /**/","D. <!-- -->"};
        string[]option6={"A. extends","B. implements","C. :","D. inherit"};
        string[]option7={"A. Queue","B. Stack","C. Dictionary","D. List"};
        string[]option8={"A. #","B. &","C. *","D. +"};
        string[]option9={"A. Float","B. Short","C. Bool","D. string"};
        string[]option10={"A. DoWhile","B. While","C. For","D. Foreach"};
        List<Questions>quiz=new List<Questions>(){
            new Questions("1. Who developed the C sharp language?",option1,'A'),
            new Questions("2. DOTNET mostly commonly  used language?",option2,'A'),
            new Questions("3. Which method is the entry point of a C# program?",option3,'C'),
            new Questions("4. Which keyword is used to create an object?",option4,'A'),
            new Questions("5. Which symbol is used for single-line comments in C#?",option5,'B'),
            new Questions("6. Which keyword is used to inherit a class?",option6,'C'),
            new Questions("7. Which collection stores key-value pairs?",option7,'C'),
            new Questions("8. Which operator is used for concatenation?",option8,'D'),
            new Questions("9. Which data type stores true/false values?",option9,'C'),
            new Questions("10. Which loop runs at least once?",option10,'A'),
        };
        int score=0;
        foreach(var q in quiz){
            Console.WriteLine(q.question);
            foreach(var n in q.options){
            Console.WriteLine(n);
            }
            Console.WriteLine("Enter the correct option between one to four(A-D)");
            char userOption=char.ToUpper(char.Parse(Console.ReadLine()));
            if(userOption==q.correctOption){
                score++;
                Console.WriteLine("Correct!");
            }
            else{
                Console.WriteLine("wrong option Correct option  is "+q.correctOption);
            }
        }
        Console.WriteLine("SUCCESSFULLY COMPLETED QUIZ");
        if(score==quiz.Count){
                Console.WriteLine("Excellent!");
        }
        else if(score>=quiz.Count/2){
                Console.WriteLine("Medium level!");
        }
        else{
            Console.WriteLine("Keep practicing!");

        }
    }
}














    