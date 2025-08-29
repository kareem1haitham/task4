using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolStudentManagerApp
{
    public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        public virtual string PrintDetails()
        {
            return $"Name: {Name}";
        }
    }

    public class Student : Person
    {
        public int StudentId { get; set; }
        public int Age { get; set; }
        public List<Course> Courses { get; set; } = new List<Course>();

        public Student(int id, string name, int age)
            : base(name)
        {
            StudentId = id;
            Age = age;
        }

        public bool Enroll(Course course)
        {
            if (!Courses.Contains(course))
            {
                Courses.Add(course);
                return true;
            }
            return false;
        }

        public override string PrintDetails()
        {
            string enrolledCourses = Courses.Count > 0 ? string.Join(", ", Courses.Select(c => c.Title)) : "No courses";
            return $"Student ID: {StudentId}, Name: {Name}, Age: {Age}, Courses: {enrolledCourses}";
        }
    }

    public class Instructor : Person
    {
        public int InstructorId { get; set; }
        public string Specialization { get; set; }

        public Instructor(int id, string name, string specialization)
            : base(name)
        {
            InstructorId = id;
            Specialization = specialization;
        }

        public override string PrintDetails()
        {
            return $"Instructor ID: {InstructorId}, Name: {Name}, Specialization: {Specialization}";
        }
    }

    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public Instructor Instructor { get; set; }

        public Course(int id, string title, Instructor instructor)
        {
            CourseId = id;
            Title = title;
            Instructor = instructor;
        }

        public string PrintDetails()
        {
            return $"Course ID: {CourseId}, Title: {Title}, Instructor: {Instructor.Name}";
        }
    }

    public class SchoolStudentManager
    {
        public List<Student> Students { get; set; } = new List<Student>();
        public List<Course> Courses { get; set; } = new List<Course>();
        public List<Instructor> Instructors { get; set; } = new List<Instructor>();

        public bool AddStudent(Student student)
        {
            if (Students.Any(s => s.StudentId == student.StudentId))
                return false;
            Students.Add(student);
            return true;
        }

        public bool AddInstructor(Instructor instructor)
        {
            if (Instructors.Any(i => i.InstructorId == instructor.InstructorId))
                return false;
            Instructors.Add(instructor);
            return true;
        }

        public bool AddCourse(Course course)
        {
            if (Courses.Any(c => c.CourseId == course.CourseId))
                return false;
            Courses.Add(course);
            return true;
        }

        public Student FindStudent(int studentId)
        {
            return Students.FirstOrDefault(s => s.StudentId == studentId);
        }

        public Course FindCourse(int courseId)
        {
            return Courses.FirstOrDefault(c => c.CourseId == courseId);
        }

        public Instructor FindInstructor(int instructorId)
        {
            return Instructors.FirstOrDefault(i => i.InstructorId == instructorId);
        }

        public bool EnrollStudentInCourse(int studentId, int courseId)
        {
            Student student = FindStudent(studentId);
            Course course = FindCourse(courseId);
            if (student != null && course != null)
                return student.Enroll(course);
            return false;
        }

        public bool IsStudentEnrolledInCourse(int studentId, string courseTitle)
        {
            Student student = FindStudent(studentId);
            return student != null && student.Courses.Any(c => c.Title.Equals(courseTitle, StringComparison.OrdinalIgnoreCase));
        }

        public string GetInstructorByCourse(string courseTitle)
        {
            Course course = Courses.FirstOrDefault(c => c.Title.Equals(courseTitle, StringComparison.OrdinalIgnoreCase));
            return course != null ? course.Instructor.Name : "Course not found";
        }
    }

    class Program
    {
        static void Main()
        {
            SchoolStudentManager manager = new SchoolStudentManager();

            while (true)
            {
                Console.WriteLine("\n1. Add Student");
                Console.WriteLine("2. Add Instructor");
                Console.WriteLine("3. Add Course");
                Console.WriteLine("4. Enroll Student in Course");
                Console.WriteLine("5. Show All Students");
                Console.WriteLine("6. Show All Courses");
                Console.WriteLine("7. Show All Instructors");
                Console.WriteLine("8. Find Student by ID");
                Console.WriteLine("9. Find Course by ID");
                Console.WriteLine("10. Exit");
                Console.WriteLine("11. Check if Student is enrolled in a Course");
                Console.WriteLine("12. Get Instructor by Course Name");

                Console.Write("Enter choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;

                if (choice == 10) break;

                switch (choice)
                {
                    case 1:
                        Console.Write("Student ID: "); int sid = int.Parse(Console.ReadLine());
                        Console.Write("Name: "); string sname = Console.ReadLine();
                        Console.Write("Age: "); int age = int.Parse(Console.ReadLine());
                        manager.AddStudent(new Student(sid, sname, age));
                        break;

                    case 2:
                        Console.Write("Instructor ID: "); int iid = int.Parse(Console.ReadLine());
                        Console.Write("Name: "); string iname = Console.ReadLine();
                        Console.Write("Specialization: "); string spec = Console.ReadLine();
                        manager.AddInstructor(new Instructor(iid, iname, spec));
                        break;

                    case 3:
                        Console.Write("Course ID: "); int cid = int.Parse(Console.ReadLine());
                        Console.Write("Title: "); string title = Console.ReadLine();
                        Console.Write("Instructor ID: "); int insid = int.Parse(Console.ReadLine());
                        Instructor instr = manager.FindInstructor(insid);
                        if (instr != null)
                            manager.AddCourse(new Course(cid, title, instr));
                        else
                            Console.WriteLine("Instructor not found");
                        break;

                    case 4:
                        Console.Write("Student ID: "); int stid = int.Parse(Console.ReadLine());
                        Console.Write("Course ID: "); int couid = int.Parse(Console.ReadLine());
                        if (manager.EnrollStudentInCourse(stid, couid))
                            Console.WriteLine("Enrollment successful");
                        else
                            Console.WriteLine("Enrollment failed");
                        break;

                    case 5:
                        foreach (var student in manager.Students)
                            Console.WriteLine(student.PrintDetails());
                        break;

                    case 6:
                        foreach (var course in manager.Courses)
                            Console.WriteLine(course.PrintDetails());
                        break;

                    case 7:
                        foreach (var instructor in manager.Instructors)
                            Console.WriteLine(instructor.PrintDetails());
                        break;

                    case 8:
                        Console.Write("Student ID: "); int fsid = int.Parse(Console.ReadLine());
                        var foundStudent = manager.FindStudent(fsid);
                        Console.WriteLine(foundStudent != null ? foundStudent.PrintDetails() : "Student not found");
                        break;

                    case 9:
                        Console.Write("Course ID: "); int fcid = int.Parse(Console.ReadLine());
                        var foundCourse = manager.FindCourse(fcid);
                        Console.WriteLine(foundCourse != null ? foundCourse.PrintDetails() : "Course not found");
                        break;

                    case 11:
                        Console.Write("Student ID: "); int checkSid = int.Parse(Console.ReadLine());
                        Console.Write("Course Title: "); string checkTitle = Console.ReadLine();
                        bool enrolled = manager.IsStudentEnrolledInCourse(checkSid, checkTitle);
                        Console.WriteLine(enrolled ? "Student is enrolled" : "Student is not enrolled");
                        break;

                    case 12:
                        Console.Write("Course Title: "); string ctitle = Console.ReadLine();
                        string instructorName = manager.GetInstructorByCourse(ctitle);
                        Console.WriteLine($"Instructor: {instructorName}");
                        break;
                }
            }
        }
    }
}
