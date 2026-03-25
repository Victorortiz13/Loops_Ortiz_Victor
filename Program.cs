namespace Loops_Ortiz_Victor
{
    internal class Program
    {   
        static void Main(string[] args)
        {
            // asks the users input of a sentance and records the users sentance and tells the user how many spaces are in their sentance from the answer of CountNumOfSpaces method
            Console.WriteLine("Why do you like programming?"); 
            string res = Console.ReadLine();
            Console.WriteLine($"Your typed sentance, \"{res}\" has {CountNumOfSpaces(res)} space(s).");

            // asks the user for a whole number and records their response and saves it as a variable then gives the sum of each single number of their whole number from the SumOfDigs method
            Console.WriteLine("Plz enter a whole number.");
            string res2 = Console.ReadLine();
            Console.WriteLine($"The sum of the single number digets of {res2} is {SumOfDigs(res2)}");
        }
        // checks how many spaces are in the res variable and counts up by one until there are no new spaces and returns the answer to the main method
        static int CountNumOfSpaces(string sentance)
        {
            int numOfSpaces = 0;
            foreach(char character in sentance) 
            {
                if (character == ' ')
                {
                    numOfSpaces++;
                }
            }
            return numOfSpaces; 
        }
        // adds the sum of each single number of res2 then returns the answer to the main method
        static int SumOfDigs(string number) 
        {
            int sum = 0;
            foreach (char dig in number) 
            {
                sum += (int)Char.GetNumericValue(dig);
            }
            return sum;
        }

    }
}
