namespace Validate_and_Format_a_Phone_Number
{
    public static class StringExtensions
    {
        public static bool IsValidPhoneNumber(this string phoneNumber)
        {
            byte count = 0;
            for (var i = 0; i < phoneNumber.Length; i++)
            {
                if (char.IsDigit(phoneNumber[i]))
                {
                    count++;
                }
            }
            if (count == 10)
                return true;
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput = "(123) 456-7890" ;
            if (userInput.IsValidPhoneNumber())
            {
                Console.WriteLine($"Valid number");
            }
            else
            {
                Console.WriteLine("Invalid phone number");
            }
        }
    }
}
