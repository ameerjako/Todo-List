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
                Console.WriteLine(new string('-',5) + " Current Todos" + new string('-',5));
                Todo.displayTodoList(todoList , false);
                //Select will have Modify , Details , Delete , MarkAsDone
                Console.WriteLine(@"
                                    (1) Add
                                    (2) Select
                                    (3) Exit
                                                  ");
                try
                {
                    var choice = int.Parse(Console.ReadLine());

                    if (choice == 3)
                        return;

                    Todo.processMenu(choice, todoList );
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
