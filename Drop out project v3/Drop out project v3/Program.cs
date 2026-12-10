using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Project__of_DropOut_Login
{
    // 12/3/2026 updated with a name showing instead of a user's email
    // 12/7/2026 updated with adding the achievements, teacher's menu
    // 12/10/2026 updated: 1 point per task (removed point input) & teacher View Class attendance confirmation

    internal class User
    {
        // Attributes
        private string email;
        private string pass;
        private string name;
        private int userPoints;

        // Constructor
        public User(string email, string pass, string name, int userPoints)
        {
            this.email = email;
            this.pass = pass;
            this.name = name;
            this.userPoints = userPoints;
        }

        public string Email { get { return email; } }
        public string Name { get { return name; } }
        public int UserPoints { get { return userPoints; } }

        public bool login(string inputEmail, string inputPass)
        {
            return inputEmail == email && inputPass == pass;
        }

        // How the account is saved: email|password|name|points
        public string ToFileLine()
        {
            return email + "|" + pass + "|" + name + "|" + userPoints;
        }

        // Sets the user's total points (saved to users.txt by the program)
        public void SetPoints(int points)
        {
            userPoints = points;
        }

        // Methods
        public void customizeUI()
        {
            Console.WriteLine(name + " is customizing their UI.");
        }

        public void contactSupport()
        {
            Console.WriteLine(name + " (" + email + ") is contacting support.");
        }
    }

    internal class TxtFileReader
    {
        private string filePath;

        public TxtFileReader(string filePath)
        {
            this.filePath = filePath;
        }

        public void CreateIfMissing()
        {
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "");
            }
        }

        public string[] ReadLines()
        {
            return File.ReadAllLines(filePath);
        }

        public void WriteLines(string[] lines)
        {
            File.WriteAllLines(filePath, lines);
        }
    }

    // ---------- TASK ----------
    internal class Task
    {
        // Attributes
        private int id;
        private string title;
        private DateTime deadline;
        private bool isCompleted;
        private int taskPoint;

        // Constructor (every task is worth 1 point)
        public Task(int id, string title, DateTime deadline, int taskPoint = 1)
        {
            this.id = id;
            this.title = title;
            this.deadline = deadline;
            this.taskPoint = 1;
            this.isCompleted = false;
        }

        public int Id { get { return id; } }
        public string Title { get { return title; } }
        public DateTime Deadline { get { return deadline; } }
        public bool IsCompleted { get { return isCompleted; } }
        public int TaskPoint { get { return taskPoint; } }

        // Methods
        public void MarkComplete()
        {
            isCompleted = true;
        }

        // A task is overdue if it is not done and the deadline has passed
        public bool IsOverdue()
        {
            return !isCompleted && deadline < DateTime.Now;
        }
    }

    // ---------- SUBJECT ----------
    internal class Subject
    {
        // Attributes
        private string courseCode;
        private string name;
        private string teacher;
        private int totalClasses;
        private int attendedClasses;
        private List<Task> tasks = new List<Task>();

        // Constructor
        public Subject(string courseCode, string name, string teacher, int totalClasses, int attendedClasses)
        {
            this.courseCode = courseCode;
            this.name = name;
            this.teacher = teacher;
            this.totalClasses = totalClasses;
            this.attendedClasses = attendedClasses;
        }

        public string CourseCode { get { return courseCode; } }
        public string Name { get { return name; } }
        public string Teacher { get { return teacher; } }
        public int TotalClasses { get { return totalClasses; } }
        public int AttendedClasses { get { return attendedClasses; } }

        // A Subject has one or more Tasks
        public void AddTask(Task task)
        {
            tasks.Add(task);
        }

        // Confirms student attendance for a class session
        public void ConfirmAttendance(bool present)
        {
            if (present && attendedClasses < totalClasses)
            {
                attendedClasses++;
            }
        }

        // Methods
        // Attendance as a percentage (0 - 100)
        public double GetAttendance()
        {
            if (totalClasses == 0) return 0;

            return (double)attendedClasses / totalClasses * 100;
        }

        public List<Task> GetTasks()
        {
            return tasks;
        }

        // Tasks that are not completed yet
        public List<Task> GetDueTasks()
        {
            List<Task> due = new List<Task>();

            foreach (Task t in tasks)
            {
                if (!t.IsCompleted)
                {
                    due.Add(t);
                }
            }

            return due;
        }

        public List<Task> GetCompletedTasks()
        {
            List<Task> done = new List<Task>();

            foreach (Task t in tasks)
            {
                if (t.IsCompleted)
                {
                    done.Add(t);
                }
            }

            return done;
        }
    }

    // ---------- TASK TRACKER ----------
    internal class TaskTracker
    {
        // Attribute
        private List<Subject> subjects = new List<Subject>();

        public void AddSubject(Subject subject)
        {
            subjects.Add(subject);
        }

        public List<Subject> GetSubjects()
        {
            return subjects;
        }

        // Finds a subject by its course code (null if there is none)
        public Subject FindSubject(string courseCode)
        {
            foreach (Subject s in subjects)
            {
                if (s.CourseCode == courseCode)
                {
                    return s;
                }
            }

            return null;
        }

        // Finds a task by its id in any subject (null if there is none)
        public Task FindTask(int id)
        {
            foreach (Subject s in subjects)
            {
                foreach (Task t in s.GetTasks())
                {
                    if (t.Id == id)
                    {
                        return t;
                    }
                }
            }

            return null;
        }

        // Methods
        // Tasks that match isCompleted, earliest deadline first
        public List<Task> GetTasksByDeadline(bool isCompleted)
        {
            List<Task> result = new List<Task>();

            foreach (Subject s in subjects)
            {
                foreach (Task t in s.GetTasks())
                {
                    if (t.IsCompleted == isCompleted)
                    {
                        result.Add(t);
                    }
                }
            }

            // Simple sort: earliest deadline first
            for (int i = 0; i < result.Count; i++)
            {
                for (int j = i + 1; j < result.Count; j++)
                {
                    if (result[j].Deadline < result[i].Deadline)
                    {
                        Task temp = result[i];
                        result[i] = result[j];
                        result[j] = temp;
                    }
                }
            }

            return result;
        }

        public List<Task> GetTasksBySubject(string subjectCode)
        {
            foreach (Subject s in subjects)
            {
                if (s.CourseCode == subjectCode)
                {
                    return s.GetTasks();
                }
            }

            return new List<Task>();   // no subject with that code
        }

        // All tasks not completed yet, across every subject
        public List<Task> GetDueTasks()
        {
            List<Task> due = new List<Task>();

            foreach (Subject s in subjects)
            {
                due.AddRange(s.GetDueTasks());
            }

            return due;
        }

        public List<Task> GetCompletedTasks()
        {
            List<Task> done = new List<Task>();

            foreach (Subject s in subjects)
            {
                done.AddRange(s.GetCompletedTasks());
            }

            return done;
        }

        // Percent of tasks with a deadline between start and end that are completed
        public double CalculateProgress(DateTime start, DateTime end)
        {
            int total = 0;
            int completed = 0;

            foreach (Subject s in subjects)
            {
                foreach (Task t in s.GetTasks())
                {
                    if (t.Deadline >= start && t.Deadline <= end)
                    {
                        total++;

                        if (t.IsCompleted)
                        {
                            completed++;
                        }
                    }
                }
            }

            if (total == 0) return 0;

            return (double)completed / total * 100;
        }

        // The user's points plus the points of every completed task (1 point each)
        public int CalculatePoints(int userPoints)
        {
            int total = userPoints;

            foreach (Task t in GetCompletedTasks())
            {
                total += t.TaskPoint;
            }

            return total;
        }
    }

    // ---------- CLASS ----------
    internal class Class
    {
        // Attributes
        private string courseCode;
        private List<string> studentList = new List<string>();

        public Class(string courseCode)
        {
            this.courseCode = courseCode;
        }

        public string CourseCode { get { return courseCode; } }

        // Methods
        public void CheckAttendance()
        {
            // Empty for now
        }

        public void CheckStudentList()
        {
            Console.WriteLine("Students in " + courseCode + ":");

            foreach (string student in studentList)
            {
                Console.WriteLine("- " + student);
            }
        }

        public void UpdateStudentList()
        {
            // Empty for now
        }
    }

    // ---------- TEACHER (from the diagram) ----------
    internal class Teacher
    {
        // Attribute
        public List<string> classes = new List<string>();

        // Method
        public void ViewClass()
        {
            Console.WriteLine("Classes:");

            foreach (string c in classes)
            {
                Console.WriteLine("- " + c);
            }
        }
    }

    // ---------- USER ACHIEVEMENTS (from the diagram) ----------
    internal class UserAchievements
    {
        // Attributes
        private string achievementID;
        private string title;
        private string description;
        private int pointReq;

        // Constructor
        public UserAchievements(string achievementID, string title, string description, int pointReq)
        {
            this.achievementID = achievementID;
            this.title = title;
            this.description = description;
            this.pointReq = pointReq;
        }

        public string AchievementID { get { return achievementID; } }
        public string Title { get { return title; } }
        public int PointReq { get { return pointReq; } }

        // An achievement is unlocked once the user has enough points
        public bool IsUnlocked(int userPoints)
        {
            return userPoints >= pointReq;
        }

        // Method
        public void DisplayUserAchievements()
        {
            Console.WriteLine("[" + achievementID + "] " + title);
            Console.WriteLine("    " + description);
            Console.WriteLine("    Points required: " + pointReq);
        }

        // Same, but the name and the status are cyan when achieved and red when not yet achieved
        public void DisplayUserAchievements(int userPoints)
        {
            bool unlocked = IsUnlocked(userPoints);

            if (unlocked)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.WriteLine("[" + achievementID + "] " + title);
            Console.ResetColor();

            Console.WriteLine("    " + description);
            Console.WriteLine("    Points required: " + pointReq);

            Console.Write("    Status: ");

            if (unlocked)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("UNLOCKED");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("LOCKED");
            }

            Console.ResetColor();
        }
    }

    internal class Program
    {
        // Two txt files: one for the users, one for the teachers
        static TxtFileReader usersFile = new TxtFileReader("users.txt");
        static TxtFileReader teachersFile = new TxtFileReader("teachers.txt");

        static List<User> users = new List<User>();
        static List<User> teachers = new List<User>();

        // The achievements are read from achievements.txt
        static TxtFileReader achievementsFile = new TxtFileReader("achievements.txt");
        static List<UserAchievements> achievements = new List<UserAchievements>();

        // The task tracker of the logged in user, saved in tasks.txt
        static TxtFileReader tasksFile = new TxtFileReader("tasks.txt");
        static TaskTracker tracker = new TaskTracker();
        static int nextTaskId = 1;

        static void Main(string[] args)
        {
            LoadAccounts(usersFile, users);
            LoadAccounts(teachersFile, teachers);
            LoadAchievements();

            bool running = true;

            // After a logout the program comes back to the login so another account can sign in
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== LOGIN ===");

                User loggedIn = null;
                bool isTeacher = false;   // true if the account was found in teachers.txt

                while (loggedIn == null)
                {
                    Console.Write("Email: ");
                    string email = Console.ReadLine();

                    Console.Write("Password: ");
                    string pass = Console.ReadLine();

                    // Check the teachers first
                    foreach (User t in teachers)
                    {
                        if (t.login(email, pass))
                        {
                            loggedIn = t;
                            isTeacher = true;
                        }
                    }

                    // Then check the users
                    if (loggedIn == null)
                    {
                        foreach (User u in users)
                        {
                            if (u.login(email, pass))
                            {
                                loggedIn = u;
                            }
                        }
                    }

                    if (loggedIn == null)
                    {
                        Console.WriteLine("\nInvalid email or password. Please try again.\n");
                    }
                }

                Console.WriteLine("\nLogin successful! Welcome, " + loggedIn.Name + ".");

                // Short pause so the welcome message can be read, then the loading starts by itself
                System.Threading.Thread.Sleep(1500);

                ShowLoading();

                if (isTeacher)
                {
                    TeacherMenu(loggedIn);
                }
                else
                {
                    // Start with a fresh tracker for this user
                    tracker = new TaskTracker();
                    nextTaskId = 1;

                    LoadTasks(loggedIn);
                    SyncPoints(loggedIn);   // points = points of the finished tasks
                    UserMenu(loggedIn);
                }

                // The menu returned, so the user logged out: short pause, then back to the login
                System.Threading.Thread.Sleep(1000);
            }
        }

        // user menu
        static void UserMenu(User user)
        {
            string choice = "";

            while (choice != "0")
            {
                Console.Clear();
                Console.WriteLine("=== STUDENT MENU ===");
                Console.WriteLine("1. Task Tracker");
                Console.WriteLine("2. Calendar");
                Console.WriteLine("3. Achievements");
                Console.WriteLine("4. Customize UI");
                Console.WriteLine("5. Calculate Grade");
                Console.WriteLine("6. Contact Support");
                Console.WriteLine("0. Logout");
                Console.Write("Choose: ");
                choice = Console.ReadLine();

                if (choice == "1")
                {
                    ViewTaskTracker(user);
                }
                else if (choice == "2")
                {
                    Calendar();
                }
                else if (choice == "3")
                {
                    ViewAchievements(user);
                }
                else if (choice == "4")
                {
                    CustomizeUI();
                }
                else if (choice == "5")
                {
                    GradeCalculator();
                }
                else if (choice == "6")
                {
                    ContactSupport();
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Logged out.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                    WaitForKey("Press any key to try again...");
                }
            }
        }

        static void Calendar()
        {
            StartPage("CALENDAR");

            // Content for this page goes here

            EndPage();
        }

        static void CustomizeUI()
        {
            StartPage("CUSTOMIZE UI");

            // Not implemented yet

            EndPage();
        }

        static void GradeCalculator()
        {
            StartPage("CALCULATE GRADE");

            // Not implemented yet

            EndPage();
        }

        static void ContactSupport()
        {
            StartPage("CONTACT SUPPORT");

            // Not implemented yet

            EndPage();
        }

        // Achievements page: the points come from the finished tasks of the Task Tracker.
        static void ViewAchievements(User user)
        {
            StartPage("ACHIEVEMENTS");

            int points = user.UserPoints;

            // Points from the Task Tracker
            Console.WriteLine("Total points: " + points);
            Console.WriteLine();
            ShowFinishedTasks();
            Console.WriteLine();

            if (achievements.Count == 0)
            {
                Console.WriteLine("No achievements yet.");
                EndPage();
                return;
            }

            // Split the achievements into the ones still locked and the ones already achieved
            List<UserAchievements> locked = new List<UserAchievements>();
            List<UserAchievements> achieved = new List<UserAchievements>();

            foreach (UserAchievements a in achievements)
            {
                if (a.IsUnlocked(points))
                {
                    achieved.Add(a);
                }
                else
                {
                    locked.Add(a);
                }
            }

            // Achievements still to earn (finished ones no longer appear here)
            PrintColored("--- IN PROGRESS (not yet achieved) ---", ConsoleColor.Red);

            if (locked.Count == 0)
            {
                Console.WriteLine("You have achieved everything!");
                Console.WriteLine();
            }

            foreach (UserAchievements a in locked)
            {
                a.DisplayUserAchievements(points);

                int needed = a.PointReq - points;
                int filled = points * 10 / a.PointReq;   // 0 - 9 blocks of a 10 block bar

                if (filled < 0)
                {
                    filled = 0;
                }

                string bar = new string('#', filled) + new string('-', 10 - filled);

                Console.WriteLine("    [" + bar + "] " + points + "/" + a.PointReq + " - " + needed + " more points needed");
                Console.WriteLine();
            }

            // What the user has already achieved
            PrintColored("--- ACHIEVED ---", ConsoleColor.Cyan);

            if (achieved.Count == 0)
            {
                Console.WriteLine("Nothing yet. Finish tasks to earn points!");
            }

            foreach (UserAchievements a in achieved)
            {
                Console.Write("[x] ");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("[" + a.AchievementID + "] " + a.Title);
                Console.ResetColor();

                Console.Write(" (" + a.PointReq + " pts) - ");

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("UNLOCKED");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("Achieved " + achieved.Count + " of " + achievements.Count + " achievements.");

            EndPage();
        }

        static void UserPreferences()
        {
            StartPage("USER PREFERENCES");
            EndPage();
        }

        static void Calendar()
        {
            StartPage("CALENDAR");
            EndPage();
        }

        static void GradeCalculator()
        {
            StartPage("GRADE CALCULATOR");
            EndPage();
        }

        // Task Tracker page (user side)
        static void ViewTaskTracker(User user)
        {
            ShowLoading();

            string choice = "";

            while (choice != "0")
            {
                Console.Clear();
                Console.WriteLine("=== TASK TRACKER ===");
                Console.WriteLine();
                ShowProgressBar();
                Console.WriteLine();
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Mark Task Complete");
                Console.WriteLine("0. Back to the menu");
                Console.Write("Choose: ");
                choice = Console.ReadLine();

                if (choice == "1")
                {
                    AddTask(user);
                }
                else if (choice == "2")
                {
                    MarkTaskComplete(user);
                }
                else if (choice != "0")
                {
                    Console.WriteLine("Invalid choice.");
                    WaitForKey("Press any key to try again...");
                }
            }
        }

        // ---------- Task Tracker functions ----------

        static void ShowProgressBar()
        {
            int done = tracker.GetCompletedTasks().Count;
            int total = done + tracker.GetDueTasks().Count;

            int width = 20;
            int filled = 0;
            int percent = 0;

            if (total > 0)
            {
                filled = done * width / total;
                percent = done * 100 / total;
            }

            Console.WriteLine("Progress: [" + new string('#', filled) + new string('-', width - filled) + "] " + percent + "% (" + done + "/" + total + " tasks)");
        }

        static Subject CreateSubject(User user, string code)
        {
            Console.Write("Subject name: ");
            string name = Console.ReadLine().Trim();

            Console.Write("Teacher: ");
            string teacher = Console.ReadLine().Trim();

            int totalClasses = ReadInt("Total classes: ");
            int attendedClasses = ReadInt("Attended classes: ");

            if (name.Contains("|") || teacher.Contains("|") || attendedClasses > totalClasses || totalClasses < 0 || attendedClasses < 0)
            {
                Console.WriteLine("\nInvalid details (no | symbol, and attended classes cannot be more than total classes).");
                return null;
            }

            Subject subject = new Subject(code, name, teacher, totalClasses, attendedClasses);

            tracker.AddSubject(subject);
            SaveTasks(user);

            return subject;
        }

        static void AddTask(User user)
        {
            StartPage("ADD TASK");

            Console.Write("Subject course code: ");
            string code = Console.ReadLine().Trim();

            Subject subject = tracker.FindSubject(code);

            // New subject: offer to add it right here, then carry on with the task
            if (subject == null)
            {
                if (code == "" || code.Contains("|"))
                {
                    Console.WriteLine("\nInvalid course code (it cannot be empty or contain |).");
                    EndPage();
                    return;
                }

                Console.Write("\n" + code + " is not in your tracker yet. Add it now? (y/n): ");
                string answer = Console.ReadLine().Trim().ToLower();

                if (answer != "y")
                {
                    EndPage();
                    return;
                }

                Console.WriteLine();
                subject = CreateSubject(user, code);

                if (subject == null)
                {
                    EndPage();
                    return;
                }

                Console.WriteLine("\nSubject " + code + " added. Now the task:\n");
            }

            Console.Write("Task title: ");
            string title = Console.ReadLine().Trim();

            if (title == "" || title.Contains("|"))
            {
                Console.WriteLine("\nInvalid title (it cannot be empty or contain |).");
                EndPage();
                return;
            }

            // Points input removed: every task is automatically worth 1 point
            DateTime deadline = ReadDate("Deadline (yyyy-mm-dd): ").Date.AddHours(23).AddMinutes(59);

            int id = nextTaskId;
            nextTaskId++;

            subject.AddTask(new Task(id, title, deadline, 1));
            SaveTasks(user);

            Console.WriteLine("\nTask added (ID " + id + ").");

            EndPage();
        }

        static void MarkTaskComplete(User user)
        {
            StartPage("MARK TASK COMPLETE");

            List<Task> due = tracker.GetDueTasks();

            // Nothing to complete: go straight back to the menu
            if (due.Count == 0)
            {
                Console.WriteLine("You have no unfinished tasks. Add a task first.");
                EndPage();
                return;
            }

            Console.WriteLine("Tasks not finished yet:");
            PrintTasks(due);
            Console.WriteLine();

            Task task = null;

            while (task == null)
            {
                Console.Write("Task ID to complete (0 to go back): ");
                string input = Console.ReadLine().Trim();

                // 0 (or just Enter) goes back to the Task Tracker menu
                if (input == "0" || input == "")
                {
                    return;
                }

                int id;

                if (!int.TryParse(input, out id))
                {
                    Console.WriteLine("Please enter a task number.");
                }
                else
                {
                    Task found = tracker.FindTask(id);

                    if (found == null)
                    {
                        Console.WriteLine("No task with that ID.");
                    }
                    else if (found.IsCompleted)
                    {
                        Console.WriteLine("That task is already completed.");
                    }
                    else
                    {
                        task = found;
                    }
                }
            }

            int oldPoints = user.UserPoints;

            task.MarkComplete();
            SaveTasks(user);     // saves the finished task in tasks.txt
            SyncPoints(user);    // moves the task's points to the user (and saves users.txt)

            Console.WriteLine("\n\"" + task.Title + "\" marked as complete. +1 point!");
            Console.WriteLine("Total points from finished tasks: " + user.UserPoints);

            // Tell the user about any achievement this unlocked
            foreach (UserAchievements a in achievements)
            {
                if (!a.IsUnlocked(oldPoints) && a.IsUnlocked(user.UserPoints))
                {
                    PrintColored("Achievement unlocked: " + a.Title + "!", ConsoleColor.Cyan);
                }
            }

            EndPage();
        }

        static void SyncPoints(User user)
        {
            int total = tracker.CalculatePoints(0);   // 0 + points of every finished task

            if (user.UserPoints != total)
            {
                user.SetPoints(total);
                SaveAccounts(usersFile, users);
            }
        }

        static void ShowFinishedTasks()
        {
            List<Task> done = tracker.GetCompletedTasks();

            Console.WriteLine("Finished tasks (" + done.Count + "):");

            if (done.Count == 0)
            {
                Console.WriteLine("  None yet. Finish a task to earn points!");
            }

            foreach (Task t in done)
            {
                Console.WriteLine("  [" + t.Id + "] " + t.Title + "  +" + t.TaskPoint + " pt");
            }
        }

        static void PrintColored(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(text);
            Console.ResetColor();
        }

        static void PrintTasks(List<Task> tasks)
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            foreach (Task t in tasks)
            {
                string status = "Pending";

                if (t.IsCompleted)
                {
                    status = "Done";
                }
                else if (t.IsOverdue())
                {
                    status = "Overdue";
                }

                Console.WriteLine("[" + t.Id + "] " + t.Title + " | Due: " + t.Deadline.ToString("yyyy-MM-dd") + " | " + t.TaskPoint + " pt | " + status);
            }
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                int value;
                if (int.TryParse(input, out value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a whole number.");
            }
        }

        static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                DateTime value;
                if (DateTime.TryParse(input, out value))
                {
                    return value;
                }

                Console.WriteLine("Please enter a valid date, for example 2026-12-15.");
            }
        }

        // ================= TEACHER MENU =================

        static void TeacherMenu(User teacher)
        {
            string choice = "";

            while (choice != "0")
            {
                Console.Clear();
                Console.WriteLine("=== TEACHER MENU ===");
                Console.WriteLine("1. View Class");
                Console.WriteLine("0. Logout");
                Console.Write("Choose: ");
                choice = Console.ReadLine();

                if (choice == "1")
                {
                    ViewClass(teacher);
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Logged out.");
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                    WaitForKey("Press any key to try again...");
                }
            }
        }

        // Teacher picks a specific class they teach, views enrolled students, and confirms attendance
        static void ViewClass(User teacher)
        {
            StartPage("VIEW CLASS");

            // Collect all distinct classes taught by this teacher across all students
            List<string> classCodes = new List<string>();
            List<string> classNames = new List<string>();

            foreach (User student in users)
            {
                tracker = new TaskTracker();
                nextTaskId = 1;
                LoadTasks(student);

                foreach (Subject s in tracker.GetSubjects())
                {
                    if (s.Teacher.Equals(teacher.Name, StringComparison.OrdinalIgnoreCase) && !classCodes.Contains(s.CourseCode))
                    {
                        classCodes.Add(s.CourseCode);
                        classNames.Add(s.Name);
                    }
                }
            }

            if (classCodes.Count == 0)
            {
                Console.WriteLine("No classes found under your name (" + teacher.Name + ").");
                EndPage();
                return;
            }

            Console.WriteLine("Your Classes:");
            for (int i = 0; i < classCodes.Count; i++)
            {
                Console.WriteLine((i + 1) + ". [" + classCodes[i] + "] " + classNames[i]);
            }

            int classChoice = ReadInt("\nSelect a class number (0 to go back): ") - 1;

            if (classChoice < 0 || classChoice >= classCodes.Count)
            {
                return;
            }

            string selectedCode = classCodes[classChoice];
            string selectedName = classNames[classChoice];

            // Inside the chosen class: show student list & confirm attendance
            string action = "";

            while (action != "0")
            {
                StartPage(selectedCode + " - " + selectedName);

                List<User> enrolledStudents = new List<User>();

                foreach (User student in users)
                {
                    tracker = new TaskTracker();
                    nextTaskId = 1;
                    LoadTasks(student);

                    Subject sub = tracker.FindSubject(selectedCode);
                    if (sub != null && sub.Teacher.Equals(teacher.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        enrolledStudents.Add(student);
                    }
                }

                Console.WriteLine("Students in " + selectedCode + ":");
                for (int i = 0; i < enrolledStudents.Count; i++)
                {
                    User student = enrolledStudents[i];
                    tracker = new TaskTracker();
                    LoadTasks(student);
                    Subject sub = tracker.FindSubject(selectedCode);

                    Console.WriteLine((i + 1) + ". " + student.Name + " | Attendance: " + sub.AttendedClasses + "/" + sub.TotalClasses + " (" + sub.GetAttendance().ToString("0.0") + "%)");
                }

                Console.WriteLine("\n1. Confirm Student Attendance");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");
                action = Console.ReadLine().Trim();

                if (action == "1")
                {
                    int studentChoice = ReadInt("\nSelect student number (0 to cancel): ") - 1;

                    if (studentChoice >= 0 && studentChoice < enrolledStudents.Count)
                    {
                        User targetStudent = enrolledStudents[studentChoice];

                        // Load target student's tracker so SaveTasks keeps all their subjects & tasks
                        tracker = new TaskTracker();
                        nextTaskId = 1;
                        LoadTasks(targetStudent);

                        Subject sub = tracker.FindSubject(selectedCode);

                        Console.Write("Confirm " + targetStudent.Name + " attended " + selectedCode + "? (y/n): ");
                        string confirm = Console.ReadLine().Trim().ToLower();

                        if (confirm == "y")
                        {
                            sub.ConfirmAttendance(true);
                            SaveTasks(targetStudent);
                            Console.WriteLine("\nAttendance confirmed! (" + sub.AttendedClasses + "/" + sub.TotalClasses + ")");
                            WaitForKey("Press any key to continue...");
                        }
                        else if (confirm == "n")
                        {
                            sub.ConfirmAttendance(false);
                            SaveTasks(targetStudent);
                            Console.WriteLine("\nMarked absent. (" + sub.AttendedClasses + "/" + sub.TotalClasses + ")");
                            WaitForKey("Press any key to continue...");
                        }
                    }
                }
            }
        }

        // ================= PAGE & FILE HELPERS =================

        static void StartPage(string title)
        {
            ShowLoading();
            Console.Clear();
            Console.WriteLine("=== " + title + " ===");
            Console.WriteLine();
        }

        static void ShowLoading()
        {
            Console.Clear();
            Console.Write("Loading");

            for (int i = 0; i < 4; i++)
            {
                System.Threading.Thread.Sleep(350);
                Console.Write(".");
            }

            System.Threading.Thread.Sleep(350);
        }

        static void EndPage()
        {
            WaitForKey("Press any key to go back to the menu...");
        }

        static void WaitForKey(string message)
        {
            Console.WriteLine("\n" + message);
            Console.ReadKey();
        }

        // Reads tasks.txt and loads the subjects and tasks of this user
        // SUBJECT|ownerEmail|courseCode|name|teacher|totalClasses|attendedClasses
        // TASK|ownerEmail|courseCode|taskID|title|deadline|points|completed (1 or 0)
        static void LoadTasks(User user)
        {
            tasksFile.CreateIfMissing();

            string[] lines = tasksFile.ReadLines();

            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;

                string[] parts = line.Split('|');

                if (parts.Length < 2 || parts[1] != user.Email) continue;   // only this user's lines

                if (parts[0] == "SUBJECT" && parts.Length == 7)
                {
                    int totalClasses;
                    int attendedClasses;

                    if (int.TryParse(parts[5], out totalClasses) && int.TryParse(parts[6], out attendedClasses))
                    {
                        tracker.AddSubject(new Subject(parts[2], parts[3], parts[4], totalClasses, attendedClasses));
                    }
                }
                else if (parts[0] == "TASK" && parts.Length == 8)
                {
                    Subject subject = tracker.FindSubject(parts[2]);

                    int id;
                    DateTime deadline;
                    int points;

                    if (subject != null && int.TryParse(parts[3], out id) && DateTime.TryParse(parts[5], out deadline) && int.TryParse(parts[6], out points))
                    {
                        Task task = new Task(id, parts[4], deadline, 1);

                        if (parts[7] == "1")
                        {
                            task.MarkComplete();
                        }

                        subject.AddTask(task);

                        if (id >= nextTaskId)
                        {
                            nextTaskId = id + 1;
                        }
                    }
                }
            }
        }

        // Saves this user's subjects and tasks, keeping every other user's lines as they are
        static void SaveTasks(User user)
        {
            List<string> lines = new List<string>();

            foreach (string line in tasksFile.ReadLines())
            {
                if (line.Trim() == "") continue;

                string[] parts = line.Split('|');

                if (parts.Length > 1 && parts[1] != user.Email)
                {
                    lines.Add(line);
                }
            }

            foreach (Subject s in tracker.GetSubjects())
            {
                lines.Add("SUBJECT|" + user.Email + "|" + s.CourseCode + "|" + s.Name + "|" + s.Teacher + "|" + s.TotalClasses + "|" + s.AttendedClasses);

                foreach (Task t in s.GetTasks())
                {
                    string done = "0";

                    if (t.IsCompleted)
                    {
                        done = "1";
                    }

                    lines.Add("TASK|" + user.Email + "|" + s.CourseCode + "|" + t.Id + "|" + t.Title + "|" + t.Deadline.ToString("yyyy-MM-dd HH:mm") + "|" + t.TaskPoint + "|" + done);
                }
            }

            tasksFile.WriteLines(lines.ToArray());
        }

        // Reads achievements.txt (id|title|description|pointReq per line)
        static void LoadAchievements()
        {
            achievementsFile.CreateIfMissing();

            string[] lines = achievementsFile.ReadLines();

            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;

                string[] parts = line.Split('|');

                if (parts.Length == 4)
                {
                    int pointReq;

                    if (int.TryParse(parts[3].Trim(), out pointReq))
                    {
                        achievements.Add(new UserAchievements(parts[0].Trim(), parts[1].Trim(), parts[2].Trim(), pointReq));
                    }
                }
            }
        }

        // Reads one txt file and fills the given list
        static void LoadAccounts(TxtFileReader file, List<User> list)
        {
            file.CreateIfMissing();

            string[] lines = file.ReadLines();

            foreach (string line in lines)
            {
                if (line.Trim() == "") continue;

                string[] parts = line.Split('|');

                string email = parts[0].Trim();
                string pass = "";
                string name = "";
                int points = 0;

                if (parts.Length == 3)
                {
                    pass = parts[1].Trim();
                    name = parts[2].Trim();
                }
                else if (parts.Length == 4 && int.TryParse(parts[3].Trim(), out points))
                {
                    pass = parts[1].Trim();
                    name = parts[2].Trim();
                }
                else if (parts.Length == 4)
                {
                    pass = parts[2].Trim();
                    name = parts[3].Trim();
                    points = 0;
                }
                else if (parts.Length == 5)
                {
                    pass = parts[2].Trim();
                    name = parts[3].Trim();
                    int.TryParse(parts[4].Trim(), out points);
                }
                else
                {
                    continue;
                }

                list.Add(new User(email, pass, name, points));
            }
        }

        // Saves the given list back into its txt file
        static void SaveAccounts(TxtFileReader file, List<User> list)
        {
            string[] lines = new string[list.Count];

            for (int i = 0; i < list.Count; i++)
            {
                lines[i] = list[i].ToFileLine();
            }

            file.WriteLines(lines);
        }
    }
}
