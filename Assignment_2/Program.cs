namespace Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                      G-NET-12-C#-3                                 ║");
            Console.WriteLine("║                      15 Questions                                  ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════════════════╝\n");


            #region Question 1
            //double d = 9.99;
            //int i = (int)d;
            //Console.WriteLine($"Question 1: {i}");

            // Output: Question 1: 9
            // Explanation: The double value 9.99 is cast to an integer, which remove the decimal part.

            #endregion

            #region Question 2
            //int n = 5;
            //double d2 = (double)n / 2;
            //Console.WriteLine($"Question 2: {d2}");

            // Output: Question 2: 2 with the int , and 2.5 with the double.
            // it doest compile but it should be: double d2 = (double)n / 2; to get the correct output of 2.5.

            #endregion

            #region Question 3

            //string y = Console.ReadLine();
            //int x = int.Parse(y);
            //Console.WriteLine($"Question 3: {x}");

            #endregion

            #region Question 4

            //string s = "12a";
            //int x= int.Parse(s);
            //Console.WriteLine($"Question 4: {x}");

            // System.FormatException: 'The input string '12a' was not in a correct format.'

            #endregion

            #region Question 5

            //try 
            //{
            //    string s = "12a";
            //    int x = int.Parse(s);
            //    Console.WriteLine($"Question 5: {x}");
            //}
            //catch (FormatException ex)
            //{
            //    Console.WriteLine($"Question 5: Invalid - {ex.Message}");
            //}

            #endregion

            #region Question 6
            //object o = 10;
            //int a = (int)o;
            //Console.WriteLine(a + 1);

            // Output: 11
            // Explanation: The object o is unboxed to an integer, and then 1 is added to it, resulting in 11.

            #endregion

            #region Question 7

            //object o = 10;
            //long l = (long)o;
            //Console.WriteLine(l);

            // Output: InvalidCastException
            // Explanation: The object o cannot be directly cast to a long because it is unboxing to an integer (int32).

            #endregion

            #region Question 8

            //try
            //    {
            //    object o = 10;
            //    long l = Convert.ToInt64(o);
            //    Console.WriteLine(l);
            //}
            //catch (InvalidCastException ex)
            //{
            //    Console.WriteLine($"-1");
            //}

            #endregion

            #region Question 9

            //string? name = null;
            //Console.WriteLine(name?.Length);

            // Output: null
            // Explanation:Since name is null, the expression name?.Length evaluates to null instead of throwing a NullReferenceException.

            #endregion

            #region Question 10

            //string? name2 = null;
            //int length = name2?.Length ?? 0;
            //Console.WriteLine(length);

            // Output: 0
            // Explanation: Since name2 is null, the expression name2?.Length result to null, and the ?? operator returns 0.

            #endregion

            #region Question 11

            //string? s = null;
            //int x = int.Parse(s ?? "0");
            //// the fix : int x = int.TryParse(s ?? "0", out x) ? x : 0;
            //Console.WriteLine(x);

            // Output: 0
            // Explanation: it's safe only for null but when it's 12a it will throw a format exception

            #endregion

            #region Question 12
            
            //string? s = null;
            //Console.WriteLine(s!.Length);

            // Output: System.NullReferenceException: 'Object reference not set to an instance of an object.'
            // fix : if (s != null) { Console.WriteLine(s.Length); } else { Console.WriteLine("s is null"); }

            #endregion

            #region Question 13
            //string? s = null;
            //int x = Convert.ToInt32(s);
            //Console.WriteLine(x);

            // Output: 0

            #endregion

            #region Question 14
            //string? s = null;

            // A
            //int a = int.Parse(s);
            // Output: System.ArgumentNullException: 'Value cannot be null. (Parameter 's')'
            // Explanation: The int.Parse method throws an ArgumentNullException when it receives a null string as input.

            // B
            //int b = Convert.ToInt32(s);
            // Output: 0
            // Explanation: The Convert.ToInt32 method returns 0 when it receives a null string as input, instead of throwing an exception.

            //Console.WriteLine($"A = {a}");
            //Console.WriteLine($"B = {b}");

            #endregion

            #region Question 15
            //string? user = null;

            //if(user != null)
            //{
            //    Console.WriteLine(user!.ToUpper());
            //}
            //else
            //{
            //    Console.WriteLine("Guest");
            //}

            #endregion
        }
    }
}