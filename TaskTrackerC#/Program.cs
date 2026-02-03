using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;


internal class Program
{
    public class Task
    {
        public required int Id { get; set; }
        public required string Description { get; set; }
        public required string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public static void PrintTasks(List<Task> tasks, string command)
    {
        if (command == "all")
        {
            foreach (var task in tasks)
            {
                if (task.Status == "notdone")
                    Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", task.Id, task.Description, "", "", task.CreatedAt, task.CreatedAt);
                if (task.Status == "inprogress")
                    Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", task.Id, "", task.Description, "", task.CreatedAt, task.CreatedAt);
                if (task.Status == "done")
                    Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", task.Id, "", "", task.Description, task.CreatedAt, task.CreatedAt);
            }
        }
        else if (command == "done")
        {
            foreach (var task in tasks)
            {
                if (task.Status == command)
                    Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", task.Id, "", "", task.Description, task.CreatedAt, task.CreatedAt);
            }
        }
        else if (command == "notdone")
        {
            foreach (var task in tasks)
            {
                if (task.Status == command)
                    Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", task.Id, task.Description, "", "", task.CreatedAt, task.CreatedAt);
            }
        }
        else if (command == "inprogress")
        {
            foreach (var task in tasks)
            {
                if (task.Status == command)
                    Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", task.Id, "", task.Description, "", task.CreatedAt, task.CreatedAt);
            }
        }

    }
    public static void ListTasks(string[] args, int argCount, List<Task> tasks)
    {
        Console.WriteLine("{0,-5} {1, -30} {2, -30} {3, -30} {4, -30} {5, -30}", "Id", "Not done", "In Progress", "Done", "Created At", "Updated At");

        if (args[0] == "list" && argCount == 1)
            PrintTasks(tasks, "all");
        else if (args[0] == "list" && argCount > 1)
        {
            if (args[1] == "done")
                PrintTasks(tasks, "done");
            else if (args[1] == "notdone")
                PrintTasks(tasks, "notdone");
            else if (args[1] == "inprogress")
                PrintTasks(tasks, "inprogress");

        }
    }

    public static void AddTask(string[] args, int argCount, List<Task> tasks)
    {
        if (argCount == 2)
        {
            var newTask = new Task
            {
                Id = tasks.Count() > 0 ? tasks.Max(t => t.Id) + 1 : 1,
                Description = args[1],
                Status = "notdone",
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };
            try
            {
                tasks.Add(newTask);
                File.WriteAllText("database.json", JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine($"Just created task with id {newTask.Id} : {newTask.Description}");
            }
            catch (System.Exception)
            {
                Console.WriteLine("Something went wrong with creating the selected task.");
            }
        }
        else
            Console.WriteLine("Please indicate what to add. Example: <program name> add <what to add>");
    }

    public static void UpdateTask(string[] args, int argCount, List<Task> tasks)
    {
        if (int.TryParse(args[1], out int taskId))
        {

        }
        else
        {
            Console.WriteLine("Invalid task id.");
        }
        if (argCount != 3 || taskId == 0)
            Console.WriteLine("to update a task description: <program name> update <task id> <new description>");
        else
        {
            try
            {
                var task = tasks.FirstOrDefault(t => t.Id == taskId);
                task.Description = args[2];
                task.UpdatedAt = DateTime.Now;

                File.WriteAllText("database.json", JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine($"Task with id: {task.Id} successfuly updated to: {task.Description}");
            }
            catch (System.Exception)
            {
                Console.WriteLine("Cant find Task, or save data");
            }

        }
    }

    public static void DeleteTask(string[] args, int argCount, List<Task> tasks)
    {
        if (argCount != 2)
            Console.WriteLine("to delete a task: <program name> delete <task id>");
        else
        {
            if (int.TryParse(args[1], out int taskId))
            {

            }
            else
            {
                Console.WriteLine("Invalid task id.");
            }
            try
            {
                var task = tasks.FirstOrDefault(t => t.Id == taskId);
                tasks.Remove(task);
                for (int i = 0; i < tasks.Count(); i++)
                {
                    tasks[i].Id = i + 1;   
                }

                File.WriteAllText("database.json", JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine($"Task with id: {task.Id} successfuly removed.");
            }
            catch (System.Exception)
            {
                Console.WriteLine("Cant find Task, or save data.");
            }

        }
    }

    public static void  UpdateTaskStatus(string[] args, int argCount, List<Task> tasks)
    {
        if (argCount != 2)
            Console.WriteLine("To change a task status please refer to the help command: <program name> -h");
        else
        {
            string newStatus = null;
            if (args[0] == "mark-done")
                newStatus = "done";
            else if (args[0] == "mark-in-progress")
                newStatus = "inprogress";
            else if (args[0] == "mark-not-done")
                newStatus = "notdone";

            
            if (int.TryParse(args[1], out int taskId))
            {

            }
            else
            {
                Console.WriteLine("Invalid task id.");
            }
            try
            {
                var task = tasks.FirstOrDefault(t => t.Id == taskId);
                if (task.Status != null)
                {
                    task.Status = newStatus;
                    task.UpdatedAt = DateTime.Now;
                }

                File.WriteAllText("database.json", JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true }));
                Console.WriteLine($"Task with id: {task.Id} status successfuly changed.");
            }
            catch (System.Exception)
            {
                Console.WriteLine("Cant find Task, or save data.");
            }

        }
    }
    private static void Main(string[] args)
    {
        int argCount = 0;
        foreach (var arg in args)
            argCount++;

        if (argCount == 0)
        {
            Console.WriteLine("Here's how to use this program: <program name> <command> <optional>");
            Console.WriteLine("Too see all available commands type <programe name> -h");
        }

        if (argCount >= 1)
        {
            if (args[0] == "-h")
            {
                Console.WriteLine("Available commands:\n\t<add> <what to add>\n\t<list> <optional> - options include <done> <notdone> <inprogress>\n\t<update> <id>\n\t<delete> <id>\n\t<mark-in-progress> <id>\n\t<mark-done> <id>\n\t<mark-not-done> <id>");
            }

            if (!File.Exists("database.json"))
            {
                File.Create("database.json").Dispose();
            }

            List<Task> tasks;
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            try
            {
                var json = File.ReadAllText("database.json");
                tasks = string.IsNullOrWhiteSpace(json) ? new List<Task>() : JsonSerializer.Deserialize<List<Task>>(json, options) ?? new List<Task>();
            }
            catch (JsonException)
            {
                Console.WriteLine("Something went wrong with reading data from file");
                tasks = new List<Task>();
            }

            /*
                here i need to start creating functions for the crud operations starting with list
                so the next if will be part of the function ex: list(string[] args, int argCount)
            */
            if (args[0] == "list")
                ListTasks(args, argCount, tasks);
            else if (args[0] == "add")
                AddTask(args, argCount, tasks);
            else if (args[0] == "update")
                UpdateTask(args, argCount, tasks);
            else if (args[0] == "delete")
                DeleteTask(args, argCount, tasks);
            else if (args[0] == "mark-done" || args[0] == "mark-not-done" || args[0] == "mark-in-progress")                 // mark-done mark-in-progress mark-not-done
                UpdateTaskStatus(args, argCount, tasks);
        }


    }
}