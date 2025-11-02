using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static StudentManager;

namespace Student_Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentManager studentManager = new StudentManager();
            CourseManager courseManager = new CourseManager();

    
            courseManager.AddCourse(new Course { CourseId = 1, CourseName = "Computer Science" });
            courseManager.AddCourse(new Course { CourseId = 2, CourseName = "Mathematics" });
            courseManager.AddCourse(new Course { CourseId = 3, CourseName = "Physics" });

     
            studentManager.AddStudent(new Student { Id = 1, Name = "Rahul", Age = 22, Course = "Computer Science" });
            studentManager.AddStudent(new Student { Id = 2, Name = "Neha", Age = 26, Course = "Mathematics" });
            studentManager.AddStudent(new Student { Id = 3, Name = "Ameer", Age = 29, Course = "Physics" });
            studentManager.AddStudent(new Student { Id = 4, Name = "Anjali", Age = 20, Course = "Computer Science" });

            Console.WriteLine("All Students:");
            studentManager.ViewStudents();

            Console.WriteLine("\nStudents above age 25:");
            var olderStudents = studentManager.FindStudentsAbove(25);
            foreach (var s in olderStudents)
                Console.WriteLine($"{s.Name} - {s.Age}");

            Console.WriteLine("\nStudents in Computer Science:");
            var csStudents = studentManager.FindStudentsByCourse("Computer Science");
            foreach (var s in csStudents)
                Console.WriteLine($"{s.Name} - {s.Course}");

    
            Console.WriteLine("\nUpdating Student ID 1...");
            studentManager.UpdateStudent(1, "Rahul Kumar", 23, "Mathematics");
            studentManager.ViewStudents();

            Console.WriteLine("\nDeleting Student ID 2...");
            studentManager.DeleteStudent(2);
            studentManager.ViewStudents();

            Console.WriteLine("\nAvailable Courses:");
            courseManager.ViewCourses();
        }
    }
}
    
    public class Student
    {
        public int Id;
        public string Name;
        public int Age;
        public string Course;
    }
    public class Course
    {
        public int CourseId;
        public string CourseName;

    }
    public class StudentManager
    {
        private List<Student> students = new List<Student>();
        
        public void AddStudent(Student student)
        {
            students.Add(student);
        }
        public void ViewStudents()
        {
            foreach (var val in students)
            {
                Console.WriteLine($"Id{val.Id} Name:{val.Name} Age:{val.Age} Course:{val.Course}");
            }
        }
        public void UpdateStudent(int newid,string newName,int newAge,string newCourse)
        {
            var student = students.FirstOrDefault(a => a.Id == newid);

            if (student != null)
            {
                student.Name = newName;
                student.Age = newAge;
                student.Course = newCourse;
                Console.WriteLine("Student Updated Successfully");
            }
            else
            {
                Console.WriteLine("Student Not Found!");
            }
        }
        public void DeleteStudent(int newid)
        {
            var student = students.FirstOrDefault(s => s.Id == newid);
            if(student!= null)
            {
                students.Remove(student);
                Console.WriteLine("Student Deleted Successfully!");
            }
            else
            {
                Console.WriteLine("Student Not Found!");
            }
        }

        public IEnumerable<Student> FindStudentsAbove(int age)
        {
            return students.Where(a => a.Age > age);
        }
        public  IEnumerable<Student> FindStudentsByCourse(string courseName)
        {
            return students.Where(a => a.Course.Equals(courseName, StringComparison.OrdinalIgnoreCase));

        }

        public class CourseManager
        {
            private List<Course> courses = new List<Course>();
            public  void AddCourse(Course course)
            {
                courses.Add(course);
            }
            public void ViewCourses()
            {
                foreach(var i in courses)
                {
                    Console.WriteLine($"Course ID :{i.CourseId} ,Course Name:{i.CourseName}");
                }
            }
        }


    }

