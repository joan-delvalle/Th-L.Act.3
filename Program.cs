using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Th_L.Act._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
           float[] scores = new float[5];
                char[] grades = new char[5];

                Console.WriteLine("=== Grade Converter ===");

                for (int i = 0; i < scores.Length; i++)
                {
                    Console.Write($"Enter percentage score #{i + 1}: ");
                    while (!float.TryParse(Console.ReadLine(), out scores[i]) || scores[i] < 0 || scores[i] > 100)
                    {
                        Console.Write("❌ Invalid input. Enter a score between 0 and 100: ");
                    }

                    // Convert to letter grade using if-else
                    if (scores[i] >= 90)
                        grades[i] = 'A';
                    else if (scores[i] >= 80)
                        grades[i] = 'B';
                    else if (scores[i] >= 70)
                        grades[i] = 'C';
                    else if (scores[i] >= 60)
                        grades[i] = 'D';
                    else
                        grades[i] = 'F';
                }

                Console.WriteLine("\n Grade Results and Feedback:");
                for (int i = 0; i < grades.Length; i++)
                {
                    Console.Write($"Score #{i + 1} ({scores[i]}%) = Grade {grades[i]} - ");
                    switch (grades[i])
                    {
                        case 'A':
                            Console.WriteLine("Excellent work!");
                            break;
                        case 'B':
                            Console.WriteLine("Great job!");
                            break;
                        case 'C':
                            Console.WriteLine("Good effort! Keep improving.");
                            break;
                        case 'D':
                            Console.WriteLine("Passed, but there's room to grow.");
                            break;
                        case 'F':
                            Console.WriteLine("Needs improvement. Don't give up!");
                            break;
                    }
                }
            
        }

    }
}

