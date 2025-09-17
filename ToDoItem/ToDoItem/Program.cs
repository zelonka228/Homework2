using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoItem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TodoItem task1 = new TodoItem("Buy computer");
            Console.WriteLine($"Task: {task1.Title}, Done: {task1.IsDone}");

            task1.MarkDone();
            Console.WriteLine($"After MarkDone: {task1.IsDone}");

            bool renameSuccess = task1.TryRename("Buy mouse and keyboard");
            Console.WriteLine($"Rename: {renameSuccess}, New title: {task1.Title}");

            bool renameFail = task1.TryRename("");
            Console.WriteLine($"Try to rename to empty: {renameFail}");

            TodoItem task2 = new TodoItem("Do homework", true);
            Console.WriteLine($"Task 2: {task2.Title}, Done: {task2.IsDone}");

            task2.MarkUndone();
            Console.WriteLine($"After MarkUndone: {task2.IsDone}");

            Console.ReadLine();
        }
    }

    public class TodoItem
    {
        private string _title;
        private bool _isDone;

        public string Title => _title;
        public bool IsDone => _isDone;

        public TodoItem(string title) : this(title, false)
        {
        }

        public TodoItem(string title, bool isDone)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be empty");
            }

            this._title = title.Trim();
            this._isDone = isDone;
        }

        public void MarkDone()
        {
            this._isDone = true;
        }

        public void MarkUndone()
        {
            this._isDone = false;
        }

        public bool TryRename(string newTitle)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
            {
                return false;
            }

            this._title = newTitle.Trim();
            return true;
        }
    }
}