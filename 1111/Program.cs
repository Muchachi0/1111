using System;
using _1111.Models;
using _1111.Managers;

namespace _1111
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the To-Do List Application!");

            var todoManager = new TodoListManager();

            todoManager.DisplayTodoList();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    
    }
}
