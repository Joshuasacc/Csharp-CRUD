using System;
using System.Security.Cryptography;
class Student_Info
{
    int id, age;
    string? name, course;
    public Student_Info(string? name, int age, string? course)
    {
        this.age = age;
        this.name = name;
        this.course = course;
    }
}
class Student_Grade
{
    public int midterm {get; set;}
    public int finals {get; set;}
}
class Program
{
    static void CreateStudent()
    {
        Console.WriteLine("CREATE STUDENT");
        Console.Write("Name: ");
        string? studentName = Console.ReadLine();
        Console.Write("Age: ");
        int studentAge = Convert.ToInt32(Console.ReadLine());
        Console.Write("Course: ");
        string? studentCourse = Console.ReadLine();

        Student_Info sampleStudent = new  Student_Info(studentName, studentAge, studentCourse);
        string[] data = File.ReadAllLines("student.txt");
        if(data.Length == 0)
        {
            File.AppendAllText("student.txt", $"1,{studentName},{studentAge},{studentCourse}\n");
        } else
        {
        string[] dataLine = data[^1].Split(',');
        int lastId = Convert.ToInt32(dataLine[0]);
            File.AppendAllText("student.txt", $"{lastId+1},{studentName},{studentAge},{studentCourse}\n");   
        }

        Console.Write("\n\nHow many Subjects do you want to enroll: ");
        int subjectsQuantity = Convert.ToInt16(Console.ReadLine());

        Dictionary<string, Student_Grade> studentGrade = new();
        
        bool sequenceOfMultiple = false;
        for(int i = 1; i <= subjectsQuantity; i++)
        {
            Console.WriteLine($"{i}) Subject/Grade");

            Console.Write("Enter a subject: ");
            string subject = Console.ReadLine()!;
            
            Console.Write("Enter a midterm grade: ");
            int midtermGrade = Convert.ToInt16(Console.ReadLine());

            Console.Write("Enter a final grade: ");
            int finalGrade = Convert.ToInt16(Console.ReadLine());

            studentGrade[subject] = new Student_Grade
            {
                midterm = midtermGrade,
                finals = finalGrade
            };
            string[] data2 = File.ReadAllLines("grades.txt");

            string[] dataLine = data2[^1].Split(',');
            int lastId = Convert.ToInt32(dataLine[0]);
            if(data2.Length == 0)
            {
                File.AppendAllText("grades.txt", $"{"1"},{subject},{studentGrade[subject].midterm},{studentGrade[subject].finals}\n");
            } 
            else if(sequenceOfMultiple == true)
            {
            File.AppendAllText("grades.txt", $"{lastId},{subject},{studentGrade[subject].midterm},{studentGrade[subject].finals}\n");
            }
            else
            {
            File.AppendAllText("grades.txt", $"{lastId+1},{subject},{studentGrade[subject].midterm},{studentGrade[subject].finals}\n");
            }
            sequenceOfMultiple = true;
        }   
    }
    static void SearchStudent()
    {
        Console.Write("Enter a student ID: ");
        int userID = Convert.ToInt32(Console.ReadLine());

        string[] allData = File.ReadAllLines("student.txt");
        foreach(string value in allData)
        {
            string[] tempValue = value.Split(","); // debug this area
            if(userID == int.Parse(tempValue[0]))
            {
                Console.WriteLine("_________________________");
                Console.WriteLine($"\nSTUDENT INFORMATION:\nName: {tempValue[1]}\nAge: {tempValue[2]}\nProgram: {tempValue[3]}");
                Console.WriteLine("_________________________");
                string[] grades = File.ReadAllLines("grades.txt");
                int counter = 1;
                foreach(var tempGrades in grades)
                {
                    string[] grades2 = tempGrades.Split(",");
                    if(userID == int.Parse(grades2[0]))
                    {
                        Console.WriteLine($"\nSubject No: {counter}");
                        Console.WriteLine($"Subject: {grades2[1]}\nMidterm: {grades2[2]}\nFinals: {grades2[3]}");
                        counter++;
                    }
                }
            }
        }
    }
    static void EditStudent()
    {
        List<string> tempValues = File.ReadAllLines("student.txt").ToList();

        Console.Write("Enter a user ID: ");
        int userID = Convert.ToInt32(Console.ReadLine());

        bool found = false;

        for (int i = 0; i < tempValues.Count; i++)
        {
            string[] tempArray = tempValues[i].Split(',');

            if (Convert.ToInt32(tempArray[0]) == userID)
            {
                found = true;

                Console.Write("Enter new name: ");
                string? newName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newName))
                    newName = tempArray[1];

                Console.Write("Enter new age: ");
                string? newAge = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newAge))
                    newAge = tempArray[2];

                Console.Write("Enter new program: ");
                string? newProgram = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(newProgram))
                    newProgram = tempArray[3];

                // Replace the existing line
                tempValues[i] = $"{tempArray[0]},{newName},{newAge},{newProgram}";

                break;
            }
        }

        if (found)
        {
            File.WriteAllLines("student.txt", tempValues);
            Console.WriteLine("Student updated successfully!");
        }
        else
        {
            Console.WriteLine("Student ID not found.");
        }
    }
    static void DeleteStudent()
    {
        List<string> tempStudents = File.ReadAllLines("student.txt").ToList();
        List<string> tempGrades = File.ReadAllLines("grades.txt").ToList();

        Console.Write("Enter a user ID: ");
        int userID = Convert.ToInt32(Console.ReadLine());

        for(int i = 0; i < tempStudents.Count; i++)
        {
            string[] studentHolder = tempStudents[i].Split(",");
            if(Convert.ToInt32(studentHolder[0]) == userID)
            {
                tempStudents.RemoveAt(i);
                break;
            }
                
            
        }
        for(int x = 0; x < tempGrades.Count; x++)
        {
            string[] gradeHolder = tempGrades[x].Split(",");
            if(Convert.ToInt32(gradeHolder[0]) == userID)
                tempGrades.RemoveAt(x);
        }
        File.WriteAllLines("student.txt", tempStudents);
        File.WriteAllLines("grades.txt", tempGrades);

        Console.WriteLine("Student deleted successfully!");

    }
    static void HomeMenu()
    {
        while(true)
        {
            Console.WriteLine("\n| Student Grade Management System |\n1) Create Student\n2) Search Student\n3) Edit Student\n4) Delete Student");
            Console.Write("\nEnter your choice: ");
            
            int finalInput;
            try
            {
                int userInput = Convert.ToInt16(Console.ReadLine());   
                finalInput = userInput;
            }
            catch(FormatException)
            {
                Console.WriteLine("Please input numbers only!");
                continue;
            }

            if(finalInput >= 1 && finalInput <= 5)
            {
                switch(finalInput)
                {
                    case 1:
                        CreateStudent();
                        break;
                    case 2:
                        SearchStudent();
                        break;
                    case 3:
                        EditStudent();
                        break;
                    case 4:
                        DeleteStudent();
                        break;
                }
            }
            break;
        }
    }
    static void Main()
    {
        HomeMenu();
    }    
}