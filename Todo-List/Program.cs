using System;
using System.Collections.Generic;

namespace Todo_List
{
    static internal class Program
    {
        static void Main(string[] args)
        {
            //We are Making a Todo-List so Hop on let's see what we will need ...

            //each todo has Id , title , description , StartedDate , doneDate , Status

            //we will need a colleciton to store all these todos and retrieve them , modify when needed .. a Simple List will suffice for NOW

            var todoList = new List<Todo>();

            Console.WriteLine("Welcome to Todo List");
            while(true)
            {
                Console.WriteLine("==========  CURRENT TODOS  ==========");
                Todo.displayTodoList(todoList , false);
                //Select will have Modify , Details , Delete , MarkAsDone
                Todo.ShowMenu();
                try
                {
                    var choice = int.Parse(Console.ReadLine());

                    if (choice == 3)
                        return;

                    Todo.processMenu(choice, todoList );
                    Console.Clear();
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                    return;
                }
            }
        }
    }
}
