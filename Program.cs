using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Performance_Tracker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of tests: ");
            int iTestCount = int.Parse(Console.ReadLine());

            // Tracking variables for overall summary
            int iTotalStudentsAcrossAllTests = 0;
            int iGrandSumOfMarks = 0;

            int iBestMark = -1;
            string sBestStudent = "None";

            int iBestTestIndex = 1;
            double dBestTestAverage = -1;

            // Loop through each test
            for (int t = 1; t <= iTestCount; t++)
            {
                Console.WriteLine($"\nTest {t}");
                Console.WriteLine("=======");

                int iStudentsInThisTest = 0;
                int iSumOfMarksInThisTest = 0;

                while (true)
                {
                    Console.Write("Do you want to enter a student? (Yes/No): ");
                    string sAnswer = Console.ReadLine().Trim().ToUpper();

                    if (sAnswer != "YES")
                    {
                        if (iStudentsInThisTest == 0)
                        {
                            Console.WriteLine("No students entered for this test.");
                        }
                        break; // Exit the student entry loop for this specific test
                    }

                    Console.Write("Enter Student Name: ");
                    string sName = Console.ReadLine();

                    Console.Write("Enter Mark (out of 100): ");
                    int iMark = int.Parse(Console.ReadLine());

                    // Determine result
                    string sResult;
                    if (iMark >= 75)
                    {
                        sResult = "Distinction";
                    }
                    else if (iMark >= 50)
                    {
                        sResult = "Pass";
                    }
                    else
                    {
                        sResult = "Fail";
                    }
                    Console.WriteLine("Result: " + sResult);

                    // Update test-specific statistics
                    iStudentsInThisTest++;
                    iSumOfMarksInThisTest += iMark;

                    // Track the overall best student
                    if (iMark > iBestMark)
                    {
                        iBestMark = iMark;
                        sBestStudent = sName;
                    }
                }

                // After finishing a test's data entry, process its averages
                if (iStudentsInThisTest > 0)
                {
                    double dTestAverage = (double)iSumOfMarksInThisTest / iStudentsInThisTest;

                    // Track which test performed the best on average
                    if (dTestAverage > dBestTestAverage)
                    {
                        dBestTestAverage = dTestAverage;
                        iBestTestIndex = t;
                    }

                    // Add to overall grand totals
                    iTotalStudentsAcrossAllTests += iStudentsInThisTest;
                    iGrandSumOfMarks += iSumOfMarksInThisTest;
                }
            }

            // --- FINAL SUMMARY ---
            Console.WriteLine("\nFINAL SUMMARY");
            Console.WriteLine("============");
            Console.WriteLine("Total Students Processed: " + iTotalStudentsAcrossAllTests);

            if (iTotalStudentsAcrossAllTests > 0)
            {
                double dOverallAverage = (double)iGrandSumOfMarks / iTotalStudentsAcrossAllTests;
                Console.WriteLine($"Overall Average: {dOverallAverage:F2}%");
                Console.WriteLine($"Best Overall Student: {sBestStudent} ({iBestMark}/100)");
                Console.WriteLine($"Best Test: Test {iBestTestIndex} (Avg: {dBestTestAverage:F2}%)");
            }
            else
            {
                Console.WriteLine("No data entered.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
