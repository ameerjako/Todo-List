using System;
using System.Collections.Generic;

namespace Todo_List
{
    internal class Todo
    {
        private static int id;
        private string description;
        private DateTime StartDate;
        private DateTime DoneDate;
        private int status;
        private string title;

        public Todo(string title , string description , DateTime StartDate , DateTime DoneDate , int status)
        {
            setId();
            this.title = title;
            this.description = description;
            this.StartDate = StartDate;
            this.DoneDate = DoneDate;
            this.status = status;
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
                if (detailed)
                {
                    foreach (Todo todo in todoList)
                    {
                        todo.displaydetailedTodo();
                    }
                }
                else
                {
                    foreach (Todo todo in todoList)
                    {
                        todo.displayTodo();
                    }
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
                case 1: Add(todoList); break;
                case 2: Select(todoList); break;
                case 3: return;
                default: return;
            }

        }

        public static void Select(List<Todo> todoList)
        {
            Console.WriteLine(@"
                                    (1) MarkAsDone
                                    (2) Detailed
                                    (3) Modify
                                    (4) Delete
                                    (5) Return Back
                                                  ");

        }

        public void displaydetailedTodo()
        {
            Console.WriteLine(
                $@"
                ID : {id}
                TITLE : {title}
                DESCRIPTION : {description}
                STATUS : {status}
                STARTDATE : {StartDate}
                DONEDATE : {DoneDate}
                "
                +
                 new string('-', 10));
        }

        public void displayTodo()
        {
            Console.Write(
                $@"
                ID : {id} TITLE : {title} STATUS : {status}
                "
                +
                 new string('-', 10));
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
            return status;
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

        public void setId()
        {
            id++;
        }

        public void setStatus(int status)
        {
            this.status = status;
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