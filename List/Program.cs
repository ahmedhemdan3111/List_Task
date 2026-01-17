namespace List
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> nums = new List<int>();
            char selection = ' '; 
            do { 
                Console.WriteLine(" Menu Options:");
                Console.WriteLine(" P . Print numbers ");
                Console.WriteLine(" A . Add a number ");
                Console.WriteLine(" M . Display mean of the numbers");
                Console.WriteLine(" S . Display the smallest number ");
                Console.WriteLine(" L . Display the largest number ");
                Console.WriteLine(" F . Find a number in the list ");
                Console.WriteLine(" C . Clear the list ");
                Console.WriteLine(" Q . Quit ");
                Console.WriteLine("Enter your choice: ");
                selection = Char.ToUpper(Console.ReadLine()[0]);

                switch (selection)
                {
                    case 'P':
                        {
                            if (nums.Count == 0)
                            {
                                Console.WriteLine("[] - the list is empty");
                            }
                            else
                            {
                                for(int i = 0; i < nums.Count; i++)
{
                                    Console.Write(nums[i] + " ");
                                }
                                Console.WriteLine();
                            }
                            break;
                        }
                    case 'A':
                        {
                            Console.WriteLine("Enter an integer to add to the list: ");
                            int numToAdd = Convert.ToInt32(Console.ReadLine());
                            nums.Add(numToAdd);
                            Console.WriteLine($"{numToAdd} added");
                            break;
                        }
                    case 'M':
                        {
                            if (nums.Count == 0)
                            {
                                Console.WriteLine("Unable to calculate the mean - no data");
                            }
                            else
                            {
                                double sum = 0;
                                for (int i = 0; i < nums.Count; i++)
                                {
                                    sum += nums[i];
                                }
                                double mean = sum / nums.Count;

                                Console.WriteLine($"The mean is: {mean}");
                            }
                            break;
                            
                        }
                        case 'S':
                        {
                            if (nums.Count == 0)
                            {
                                Console.WriteLine("Unable to determine the smallest number - list is empty");
                            }
                            else
                            {
                                int smallest = nums[0];
                                for (int i = 1; i < nums.Count; i++)
                                {
                                    if (nums[i] < smallest)
                                    {
                                        smallest = nums[i];
                                    }
                                }
                                Console.WriteLine($"The smallest number is: {smallest}");
                            }
                            break;
                        }
                        case 'L':
                        {
                            if (nums.Count == 0)
                            {
                                Console.WriteLine("Unable to determine the largest number - list is empty");
                            }
                            else
                            {
                                int largest = nums[0];
                                for (int i = 1; i < nums.Count; i++)
                                {
                                    if (nums[i] > largest)
                                    {
                                        largest = nums[i];
                                    }
                                }
                                Console.WriteLine($"The largest number is: {largest}");
                            }
                            break;
                        }
                        case 'C':
                        {
                            nums.Clear();
                            Console.WriteLine("List cleared");
                            break;
                        }
                    case 'Q':
                        {
                            Console.WriteLine("Goodbye!");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Unknown selection, please try again");
                            break;
                        }
                }
            }while ( selection != 'Q' );
        }
    }
}
