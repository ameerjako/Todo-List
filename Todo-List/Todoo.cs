using System;
using System.Collections.Generic;

namespace Todo_List
{
    public enum Status { Pending, Completed };
    internal class Todo
    {
        private Status Status;
        private static int nextID = 0;
        private readonly int id;
        private string description;
        private DateTime StartDate;
        private DateTime DoneDate;
        private string title;

        public Todo(string title , string description , DateTime StartDate , DateTime DoneDate , int status)
        {
            this.id = nextID++;
            this.title = title;
            this.description = description;
            this.StartDate = StartDate;
            this.DoneDate = DoneDate;
            this.Status = (Status)status;
        }

        public static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("┌─────────────────────────────┐");
            Console.WriteLine("│      TODO  MAIN  MENU       │");
            Console.WriteLine("├─────────────────────────────┤");
            Console.WriteLine("│  1)  Add new task           │");
            Console.WriteLine("│  2)  Select / manage task   │");
            Console.WriteLine("│  3)  Exit                   │");
            Console.WriteLine("└─────────────────────────────┘");
            Console.Write("Choose an option: ");
        }

        public static void Add(List<Todo> todoList)
        {
            Console.Write("TITLE : ");
            var title = Console.ReadLine().Trim();
            Console.Write("DESCRIPTION : ");
            var description = Console.ReadLine().Trim();
            DateTime StartDate = DateTime.Now;
            DateTime EndDate = DateTime.MaxValue;
            int status = 0;
            todoList.Add(new Todo(title, description, StartDate, EndDate, status));


        }

        public static void displayTodoList(List<Todo> todoList, bool detailed)
        {
            try
            {
                if (todoList.Count == 0)
                {
                    Console.WriteLine("Nothing Here Yet.");
                    return;
                }    
                if (detailed)
                {
                    foreach (Todo todo in todoList)
                    {
                        todo.displaydetailedTodo();
                    }
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("┌─────┬──────────────────────────┬──────────┐");
                    Console.WriteLine("│ ID  │ Title                    │ Status   │");
                    Console.WriteLine("├─────┼──────────────────────────┼──────────┤");
                    foreach (Todo todo in todoList)
                    {
                        todo.displayTodo();
                    }
                    Console.WriteLine("└─────┴──────────────────────────┴──────────┘");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return;
            }
        }

        public static void processMenu(int choice, List<Todo> todoList)
        {
            switch (choice)
            {
                case 1:
                    Add(todoList); break;
                case 2:
                    Select(todoList); break;
                default:
                    return;
            }

        }

        public void edit()
        {
            Console.WriteLine("Editing .. Leave blank to keep the original.\n");

            Console.Write("Title       : ");
            var t = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(t))          
                setTitle(t);

            Console.Write("Description : ");
            var d = Console.ReadLine().Trim();
            if (!string.IsNullOrEmpty(d))          
                setDescription(d);

        }
        public static void Select(List<Todo> todoList)
        {
            Console.Write("Choose ID :");
            var id = int.Parse(Console.ReadLine());

            while (true)
            {
                Console.WriteLine();
                Console.Clear();
                Console.WriteLine();
                Console.WriteLine($"════════════════════════════════════");
                Console.WriteLine($"  NOW WORKING ON  ID → {id}  ");
                Console.WriteLine($"  TITLE → {todoList[id].getTitle()}              ");
                Console.WriteLine($"════════════════════════════════════");
                Console.WriteLine();
                Console.WriteLine();
                Console.WriteLine("┌──────────────────────────────┐");
                Console.WriteLine("│      TASK  –  WHAT NEXT?     │");
                Console.WriteLine("├──────────────────────────────┤");
                Console.WriteLine("│ 1) Mark as completed         │");
                Console.WriteLine("│ 2) Show details              │");
                Console.WriteLine("│ 3) Edit title / description  │");
                Console.WriteLine("│ 4) Back to main menu         │");
                Console.WriteLine("└──────────────────────────────┘");
                Console.Write("Choose: ");

                var choice = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        todoList[id].setStatus(1); todoList[id].setDoneDate(DateTime.Now); break;
                    case 2:
                        todoList[id].displaydetailedTodo(); break;
                    case 3:
                        todoList[id].edit(); break;
                    case 4:
                        return;
                    default:
                        return;
                }
            }
        }

        public void displaydetailedTodo()
        {
            var doneStr = DoneDate == DateTime.MaxValue
              ? "—"
              : DoneDate.ToString("yyyy-MM-dd hh:mm tt");
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine($"  ID          : {id}");
            Console.WriteLine($"  Title       : {title}");
            Console.WriteLine($"  Description : {description}");
            Console.WriteLine($"  Status      : {Status}");
            Console.WriteLine($"  Started     : {StartDate:yyyy-MM-dd hh:mm tt}");
            Console.WriteLine($"  Done        : {doneStr}");
            Console.WriteLine(new string('─', 50));

            Console.WriteLine("\nPress any key to continue…");
            Console.ReadKey(true);
        }

        public void displayTodo()
        {
            Console.WriteLine($"  {id,3} │ {title,-25} │ {Status}");
        }

        public string getDescription()
        {
            return description;
        }
        public int getId()
        {
            return id;
        }

        public int getStatus()
        {
            return (int)Status;
        }

        public string getTitle()
        {
            return title;
        }

        public DateTime getStartDate()
        {
            return StartDate;
        }

        public DateTime getDoneDate()
        {
            return DoneDate;
        }

        public void setStatus(int status)
        {
            this.Status = (Status)status;
        }
        public void setTitle(string title)
        {
            this.title = title;
        }
        public void setDescription(string description)
        {
            this.description = description;
        }
        public void setStartDate(DateTime StartDate)
        {
           this.StartDate = StartDate;
        }
        public void setDoneDate(DateTime DoneDate)
        {
            this.DoneDate = DoneDate;
        }
    }
}