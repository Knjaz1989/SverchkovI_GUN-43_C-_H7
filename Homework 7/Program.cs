using System.Threading;

namespace Homework_7
{
    internal class Program
    {
        static Stack<string> _history = new Stack<string>();

        private class ListTask
        {
            private List<string> _listOfStrings = new List<string> { "Hello", ",", "world" };

            private void AddInTheEnd()
            {
                Console.Write("Please, enter a string to add it to the end of the list. To exit write '-exit': ");
                while (true)
                {
                    string newString = Console.ReadLine();
                    if (newString == "-exit") {
                        Undo();
                        return;
                    }
                    else if (newString == "")
                    {
                        Console.Write("Incorrect value. String may not be empry. Try again: ");
                    }
                    _listOfStrings.Add(newString);
                    break;
                }
            }

            private void AddInTheMiddle()
            {
                Console.Write("Please, enter a string to add it to the middle of the list. To exit write '-exit': ");
                while (true)
                {
                    string newString = Console.ReadLine();
                    if (newString == "-exit") {
                        Undo();
                        return;
                    }
                    else if (newString == "")
                    {
                        Console.Write("Incorrect value. String may not be empry. Try again: ");
                    }
                    int middleIndex = _listOfStrings.Count / 2;
                    _listOfStrings.Insert(middleIndex, newString);
                    break;
                }
            }

            private void ShowListOfStrings() 
            {
                string strings = string.Join(", ", _listOfStrings);
                Console.WriteLine("Elements of list: " + strings);
            }

            public void TaskLoop()
            {
                // Создаем список из делегатов Action
                var methods = new List<Action> { AddInTheEnd, AddInTheMiddle };

                // Проходим циклом и вызываем каждый
                foreach (var method in methods)
                {
                    if (_history.Count > 0)
                    {
                        ShowListOfStrings();
                        method(); // Вызов метода
                    }
                    else { return; }
                }  
            }

            private void Undo()
            {
                var operation = _history.Pop();
                Console.WriteLine("Exit from operation " + operation);
            }
        }

        private class DictionaryTask
        {
            private Dictionary<string, int> _dictionary = new Dictionary<string, int>();

            private void Undo()
            {
                _history.Pop();
                Console.WriteLine("Return to the back menu");
            }

            private void ShowTaskLoopMenu()
            {
                Console.WriteLine("Commands:");
                Console.WriteLine("\t1 - Add student with grade");
                Console.WriteLine("\t2 - Show grade by student");
                Console.WriteLine("\tquit - Return to the back menu");
                Console.Write("Please, enter the command: ");
            }

            private void ShowLocalMenu()
            {
                Console.WriteLine("Commands:");
                Console.WriteLine("\tquit - Return to the back menu");
            }

            private string _GetStudentName()
            {
                while (true)
                {
                    Console.Write("Please, enter student name: ");
                    string studentName = Console.ReadLine();
                    if (studentName.All(char.IsLetter))
                    {
                        return studentName.ToLower();
                    }
                    Console.WriteLine("Incorrect name. Name must contain only letters.");
                }
            }

            private int _GetStudentGrade()
            {
                while (true)
                {
                    Console.Write("Please, enter student grade: ");
                    string input = Console.ReadLine();
                    if (input == "quit")
                    {
                        return 0;
                    }
                    bool isInt = int.TryParse(input, out int studentGrade);
                    if (!isInt)
                    {
                        Console.WriteLine("Incorrect grade. Grade must contain only digits.");
                    }
                    else if (studentGrade > 5 || studentGrade < 2)
                    {
                        Console.WriteLine("Incorrect grade. Integer must be greater then 1 and less then 6!");
                    }
                    else { return studentGrade; }
                    
                }

            }

            private void SetStudentWithGrade()
            {
                ShowLocalMenu();
                string studentName = _GetStudentName();
                if (studentName == "quit")
                {
                    return;
                }
                int studentGrade = _GetStudentGrade();
                if (studentGrade == 0)
                {
                    return;
                }
                _dictionary.Add(studentName, studentGrade);
                Console.WriteLine("Student added successfully!");
            }

            private void ShowStudentGrade()
            {
                ShowLocalMenu();
                while (true)
                {
                    if (_history.Count == 2)
                    {
                        Console.Write("Enter student name: ");
                        string studentName = Console.ReadLine().ToLower();
                        if (studentName == "quit")
                        {
                            Undo();
                            return;
                        }
                        bool success = _dictionary.TryGetValue(studentName, out int value);
                        if (success is false)
                        {
                            Console.WriteLine("Student with such name does not exist.");
                        }
                        else
                        {
                            Console.WriteLine(value);
                        }
                    }
                }
            }

            public void TaskLoop()
            {
                ShowTaskLoopMenu();
                while (true)
                {
                    if (_history.Count != 1)
                    {
                        return;
                    }
                    string command = Console.ReadLine();
                    switch (command)
                    {
                        case "1":
                            SetStudentWithGrade();
                            ShowTaskLoopMenu();
                            break;
                        case "2":
                            _history.Push(command);
                            ShowStudentGrade();
                            ShowTaskLoopMenu();
                            break;
                        case "quit":
                            Undo();
                            break;
                        default:
                            Console.Write("Incorrect command. Try again: ");
                            break;
                    }
                }

            }

        }

        private class TwoLinkedList
        {

            private class Node
            {
                public int Value;
                public Node Next;
                public Node Prev;

                public Node(int value) { Value = value; }
            }

            public void TaskLoop()
            {
                int maxCount = 4;
                Node prevNode = null;
                var listOfNumbers = new LinkedList<int>();
                for (int i = 0; i < maxCount;  i++)
                {
                    Console.Write("Set number " + (i + 1) + ": ");
                    int.TryParse(Console.ReadLine(), out int result);
                    listOfNumbers.AddLast(result);
                }

                var current = listOfNumbers.First;
                while (current != null)
                {
                    Console.WriteLine(current.Value);
                    current = current.Next;
                }

                current = listOfNumbers.Last;
                while (current != null)
                {
                    Console.WriteLine(current.Value);
                    current = current.Previous;
                }
            }
        }

        private static void CheckTaskFirst()
        {
            var listTask = new ListTask();
            listTask.TaskLoop();
        }

        private static void CheckTaskSecond()
        {
            var listTask = new DictionaryTask();
            listTask.TaskLoop();
        }

        private static void CheckTaskThird()
        {
            var listTask = new TwoLinkedList();
            listTask.TaskLoop();
        }

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Write("Enter 1,2 or 3 to check task, 'quit' to finish: ");
                string userInput = Console.ReadLine();
                if (int.TryParse(userInput, out int result))
                {
                    switch (result)
                    {
                        case 1:
                            _history.Push(result.ToString());
                            CheckTaskFirst();
                            break;
                        case 2:
                            _history.Push(result.ToString());
                            CheckTaskSecond();
                            break;
                        case 3:
                            CheckTaskThird();
                            break;
                    }
                }
                else if (userInput == "quit")
                {
                    Console.WriteLine("Take care");
                    break;
                }
            } 
        }
    }
}
