namespace Exercise12BonusChallenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Choose a number between -1000 and 999: ");
            int number = int.Parse(Console.ReadLine());

            while (number < -1000 || number > 999)
            {
                Console.Write("Choose a number between -1000 and 999: ");
                number = int.Parse(Console.ReadLine());

            }
            while (number >= -1000 && number <= 999)
            {
                if ((number % 2 == 0 && number > 0) || number == 999)
                {
                    Console.WriteLine(number);
                }
                number++;
             }
        }
    }
}

// Positive and negative gherkin scenarios to cover the feature:


//   Scenario Outline: Verify all positive even numbers and number 999 are printed when value between -1000 and 999 is submitted into the input field

//	        Given the input field is displayed on the page
//	        When I input value <value>
//	        And click submit
//       Then all positive even numbers from <value> until 999 included are printed
             
//             Examples:
//                 | value |
//                 | -1000 |
//                 | -999  |
//                 | 998   |
//                 | 999   |



//   Scenario Outline: Verify user is repeatedly asked to choose a number, if the input value is smaller than -1000 or bigger than 999

//	        Given the input field is displayed on the page
//	        When I input value <value>
//	        And click submit
//       Then the prompt to choose a number is again presented on the screen
            
//             Examples:
//                 | value |
//                 | -1001 |
//                 | 1000  |
