//file : StudentsV1.cs
// keep this one!
using System;
namespace LentA1L2.StudentsV1
{
    public record Student1(string Id, string Name, int AcadYear);

    public static class StudentsV1Tools {
        public static string StudentToStringTuple(Student1 s)
        {
            return "not implemented yet";
        }//StudentToStringTuple

        public static string StudentToCSV(Student1 s)
        {
            return "not implemented yet";
        }//StudentToCSV

        public static string StudentToFormattedLine(Student1 s, Dictionary<string, int> Widths, char Separator = '|')
        {
            return "not implemented yet";
        }//StudentToFormattedLine

        public static List<Student1> LoadFromFile(string FilePath)
        {
            /*
            var students = new List<Student1>();
            var lines = System.IO.File.ReadAllLines(FilePath);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 3)
                {
                    var student = new Student1(parts[0].Trim(), parts[1].Trim(), int.Parse(parts[2].Trim()));
                    students.Add(student);
                }
            }
            return students;
            */
            //Mr Hs Pythonic Version
            var Data = new List<Student1>();
    
            
            return Data;
        }//LoadFromFile

        public static void SaveToFile(string FilePath, 
                                      List<Student1> StudentsTable,
                                      bool Append=true
                                     )
        {
            /*
            var lines = new List<string>();
            foreach (var student in Students)
            {
                lines.Add(StudentToCSV(student));
            }
            System.IO.File.WriteAllLines(FilePath, lines);
            */

            //Mr Hs Pythonic Version
            

        }//SaveToFile

        public static void ShowStudentTable(List<Student1> StudentsTable, Dictionary<string, int> Widths, char Separator = '|')
        {
            //Header
            string header = $"{"Id".PadRight(Widths["Id"])}{Separator} {"Name".PadRight(Widths["Name"])}{Separator} {"AcadYear".PadRight(Widths["AcadYear"])}";
            Console.WriteLine(header);
            Console.WriteLine(new string('-', header.Length));
            //Data Rows
            foreach (var student in StudentsTable)
            {
                Console.WriteLine(StudentToFormattedLine(student, Widths, Separator));
            }
        }//ShowStudentTable

        public static List<int> LinearSearchFindAll(List<Student1> StudentsTable,
                                string NameToFind)
        {
           var Results = new List<int>();
           
           return Results;
        }//Linear Search

        public static int BinarySearch(List<Student1> StudentsTable,
                                string NameToFind)
        {
            return -1;
            
        }//Binary Search

        public static void BubleSort(List<Student1> Data, string ByKey)
        {
            
        }//BubbleSort

    }//class StudentsV1Tools
}//namespace LentA1L2.StudentsV1
