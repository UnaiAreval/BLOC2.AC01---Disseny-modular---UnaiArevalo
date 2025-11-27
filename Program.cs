using System;

public class Program
{
    public static void Main()
    {
        const string ExercicesMenu = """
            Select an exercicie:
                [1] - Enter a number and see if it is in a [5 - 50] range

                [0] - Exit

             -> 
            """;
        const string NoValidInput = "The introduced value is NOT value!!";
        const string DefaultOption = "The selected option was not found";
        const string PressToContinue = "Press any key to continue...";
        const string MsgEnterNum = "Enter a number: ";
        const string MsgExit = "Good Bye";

        int optionChose; //used in a menu to select an option
        int num; // used for the numbers introduced by the user to calculate
        bool validInput = true;
        bool stop = false;

        // EXERCICE 1 CONSTS AND VALUES
        const string MsgInRange = "The num is in range";
        const string MsgNotInRange = "The num is NOT in range";
        const int Max = 50;
        const int Min = 5;


        do
        {
            do
            {
                Console.Clear();
                if (!validInput)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(NoValidInput);
                }
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(ExercicesMenu);
                validInput = Int32.TryParse(Console.ReadLine(), out optionChose);
            } while (!validInput);

            switch (optionChose)
            {
                case 0:
                    stop = true;
                    break;
                case 1:
                    do
                    {
                        Console.Clear();
                        if (!validInput)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(NoValidInput);
                        }
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(MsgEnterNum);
                        validInput = Int32.TryParse(Console.ReadLine(), out num);
                    } while (!validInput);

                    Console.WriteLine(NumInRange(num, Max, Min) ? MsgInRange : MsgNotInRange);
                    break;
                default:
                    Console.WriteLine(DefaultOption);
                    break;
            }
            if (optionChose != 0) 
            {
                Console.WriteLine(PressToContinue);
                Console.ReadKey(false);
            }
        } while (!stop);
        Console.Clear();
        Console.WriteLine(MsgExit);
    }

    public static bool NumInRange(int num, int max, int min)
    {
        if (num <= max && num >= min) return true;
        else return false;
    }
}