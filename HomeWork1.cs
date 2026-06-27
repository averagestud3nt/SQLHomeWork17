using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Text;

namespace SQLConsoleApp2;
class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    private const uint MB_YESNOCANCEL = 0x00000003;
    private const uint MB_YESNO = 0x00000004;
    private const uint MB_OKCANCEL = 0x00000001;

    static int ComputerGuess(int maxValue, int minValue, int setNumber)
    {
        int MaxValue = maxValue;
        int MinValue = minValue;

        int computerGuess = 0;
        int previousGuess = 0;
        previousGuess = computerGuess;
        do
        {
            computerGuess = Random.Shared.Next(minValue, maxValue);
        } while (previousGuess == computerGuess && computerGuess != setNumber);

        return computerGuess;
    }

    static void SetUpStage()
    {
        bool playing = true;
        do
        {
            switch(MessageBox(IntPtr.Zero, "Play Guessing Game?", "Window", MB_YESNO))
            {
                case 6:
                    GuessingStage();
                    break;
                case 7:
                    playing = false;
                    break;
                default:
                    playing = false;
                    break;
            }
        } while (playing);

    }
    static void GuessingStage()
    {
        bool playing = true;
        int? maxValue = null;
        int? minValue = null;

        Console.WriteLine("Choose a number computer will try to guess:");
        int number = int.Parse(Console.ReadLine());
        int computerGuess;
        do
        {
            if (maxValue == null && minValue == null )
            {
                computerGuess = ComputerGuess(int.MaxValue, int.MinValue, number);
            }
            else if (maxValue == null)
            {
                computerGuess = ComputerGuess(int.MaxValue, (int)minValue, number);
            }
            else if (minValue == null)
            {
                computerGuess = ComputerGuess((int)maxValue, int.MinValue, number);
            }
            else
            {
                computerGuess = ComputerGuess((int)maxValue, (int)minValue, number);

            }
            switch (MessageBox(IntPtr.Zero, $"Computer Guess: {computerGuess}\n(yes - lower, no - higher, cancel - submit answer)", "Window", MB_YESNOCANCEL))
            {
                case 6:
                    if (computerGuess > number)
                        maxValue = computerGuess + 1;
                    break;
                case 7:
                    if (computerGuess < number)
                        minValue = computerGuess;
                    break;
                case 2:
                    if (computerGuess == number)
                    {
                        MessageBox(IntPtr.Zero, $"Computer Final Guess: {computerGuess}\nWich was correct", "Window", MB_OKCANCEL);
                    }
                    else
                    {
                        MessageBox(IntPtr.Zero, $"Computer Final Guess: {computerGuess}\nWich was uncorrect", "Window", MB_OKCANCEL);
                    }
                    playing = false;
                    break;
                default:
                    playing = false;
                    break;
            }
        } while (playing);
    }
    static void Main()
    {
        SetUpStage();
        Console.WriteLine("Thanks for playing");
    }
}
