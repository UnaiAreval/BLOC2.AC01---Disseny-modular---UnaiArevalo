using System;

public class Program
{
    public static void Main()
    {
        const string ExercicesMenu = """
            Select an exercicie:
                [1] - Enter a number and see if it is in a [5 - 50] range
                [2] - Enter a temperature and change it mesurment system (Cº to Fº,  Fº to Cº  or  Cº to K)

                [0] - Exit

             -> 
            """;
        const string NoValidInput = "The introduced value is NOT valid!!";
        const string DefaultOption = "The selected option was not found";
        const string PressToContinue = "Press any key to continue...";
        const string MsgEnterNum = "Enter a number: ";
        const string MsgExit = "Good Bye";

        int optionChose = 0; //used in a menu to select an option
        int num = 0; // used for the numbers introduced by the user to calculate
        bool validInput = true;
        bool stop = false;

        // EXERCICE 1
        const string MsgInRange = "The num is in range";
        const string MsgNotInRange = "The num is NOT in range";
        const int Max = 50;
        const int Min = 5;

        // EXERCICE 2
        const string MsgAskTemperature = """
            Enter the temperature:
                -> 
            """;
        const string TemperatureChangeMenu = """
            To which temperature system do you want to convert?
                [1] - Celsius to Fahrenheit
                [2] - Fahrenheit to Celsius
                [3] - Celsius to Kelvin

             -> 
            """;
        const string MsgCToF = "{0} Cº converted to Fº is {1}";
        const string MsgFToC = "{0} Fº converted to Cº is {1}";
        const string MsgCToK = "{0} Cº converted to K is {1}";
        const string MsgNoValidTemp = "The temperature can't be lower than the absolute zero";
        const double MinCelsTemp = -273.15;
        const double MinFahrTemp = -459.67;

        double temperature = 0;
        double tempChanged;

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
                case 2:
                    AskForDouble(out temperature, ref validInput, MsgAskTemperature, NoValidInput);
                    AskForInteger(out optionChose, ref validInput, TemperatureChangeMenu, NoValidInput);
                    Console.ForegroundColor= ConsoleColor.Yellow;
                    switch (optionChose)
                    {
                        case 1:
                            if (temperature >= MinCelsTemp)
                            {
                                ChangeCelsToFahr(temperature, out tempChanged);
                                Console.WriteLine(MsgCToF, temperature, tempChanged);
                            }
                            else
                            {
                                Console.WriteLine(MsgNoValidTemp);
                            }
                            break;
                        case 2:
                            if (temperature >= MinFahrTemp)
                            {
                                ChangeFahrToCels(temperature, out tempChanged);
                                Console.WriteLine(MsgFToC, temperature, tempChanged);
                            }
                            else
                            {
                                Console.WriteLine(MsgNoValidTemp);
                            }
                            break;
                        case 3:
                            if (temperature >= MinCelsTemp)
                            {
                                ChangeCelsToKelv(temperature, out tempChanged);
                                Console.WriteLine(MsgCToK, temperature, tempChanged);
                            }
                            else
                            {
                                Console.WriteLine(MsgNoValidTemp);
                            }
                            break;
                    }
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

    public static void AskForInteger(out int askedNum, ref bool validInput, string msgAskForNum, string noValidInput)
    {
        do
        {
            Console.Clear();
            if (!validInput)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(noValidInput);
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(msgAskForNum);
            validInput = Int32.TryParse(Console.ReadLine(), out askedNum);
        } while (!validInput);
    }
    public static void AskForDouble(out double askedNum, ref bool validInput, string msgAskForNum, string noValidInput)
    { 
        do
        {
            Console.Clear();
            if (!validInput)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(noValidInput);
            }
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(msgAskForNum);
            validInput = Double.TryParse(Console.ReadLine(), out askedNum);
        } while (!validInput);
    }
    public static bool NumInRange(int num, int max, int min)
    {
        if (num <= max && num >= min) return true;
        else return false;
    }

    public static void ChangeCelsToKelv(double temp, out double newTemp)
    {
        newTemp = Math.Round(temp + 273.15, 2);
    }
    public static void ChangeFahrToCels(double temp, out double newTemp)
    {
        newTemp = Math.Round((temp - 32) / 1.8, 2);
        newTemp = Math.Round((temp * 1.8) + 32, 2);
    }
    public static void ChangeCelsToFahr(double temp, out double newTemp)
    {
        newTemp = Math.Round((temp * 1.8) + 32, 2);
    }
}