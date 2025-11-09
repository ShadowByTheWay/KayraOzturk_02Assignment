using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Activation;
using System.Text;
using System.Threading.Tasks;

namespace deneme
{
    internal class Program
    {
         //LEVEL 1.
        static bool IsEvenOrOdd(int number)
        {
            //1. Is even or odd)

            bool isEven = false;
            if (number % 2 == 0)
            {
                Console.WriteLine("Even");
                isEven = true;
            }
            else
            {
                Console.WriteLine("Odd");
            }
            return isEven;
        }
        static bool HealthCritical()
        {
            //3. IsHealthCritical
            int health;
            Random random = new Random();
            health = random.Next(0, 51);
            bool isCritical = false;
            if (health < 20)
            {
                Console.WriteLine("Health is critical: " + health);
                isCritical = true;
            }
            else
            {
                Console.WriteLine("Health is okay: " + health);
            }
            return isCritical;
        }
        static string OddOrEven()
        {

            //2. Return the largest number entered
            Console.WriteLine("Enter your 2 numbers:");
            int num1;
            int num2;
            string largestNumber;
            Console.ReadLine();
            num1 = Convert.ToInt32(Console.ReadLine());
            num2 = Convert.ToInt32(Console.ReadLine());
            if (num1 > num2)
            {
                Console.WriteLine("The largest number is: " + num1);
                largestNumber = num1.ToString();
            }
            else
            {
                Console.WriteLine("The largest number is: " + num2);
                largestNumber = num2.ToString();
            }
            return largestNumber;
        }
        static bool CanPlayerJump()
        {
            //4. CanPlayerJump
            bool isGrounded = true;
            bool hasStamina = true;
            bool canJump = false;

            if (isGrounded && hasStamina)
            {
                Console.WriteLine("Player can jump.");
                canJump = true;
            }
            else
            {
                Console.WriteLine("Player cannot jump.");
            }
            return canJump;
        }
        static bool CanPlayerUseSpecialAbility()
        {
            //5. CanPlayerUseSpecialAbility
            int magicPoint;
            bool HasPowerUp = false;
            Random random = new Random();
            magicPoint = random.Next(0, 3);
            if (magicPoint > 1)
            {
                Console.WriteLine("Can use spell.");
                HasPowerUp = true;

            }
            return HasPowerUp;
        }

        static int ClampToZero(int value)
        {
            //6. ClampToZero
            Console.WriteLine("Enter a number to clamp:");
            Console.ReadLine();
            value = Convert.ToInt32(Console.ReadLine());
            if (value < 0)
            {
                value = 0;
            }
            return value;
        }

        static bool isPositive()
        {
            //7. IsPositive
            Console.WriteLine("Enter a number to check if it's positive:");
            int number;
            bool isPositive = false;
            Console.ReadLine();
            number = Convert.ToInt32(Console.ReadLine());
            if (number > 0)
            {
                isPositive = true;
            }
            return isPositive;
        }

        static int AbsoluteValue()
        {
            //8. AbsoluteValue
            int value;
            Console.WriteLine("Enter a number to get its absolute value:");
            Console.ReadLine();
            value = Convert.ToInt32(Console.ReadLine());
            if (value < 0)
            {
                value = -value;
            }
            return value;
        }

        static bool CanAfford()
        {
            //9. CanAfford
            int playerGold;
            bool canAfford = false;
            int itemCost = 10;
            Console.WriteLine("How much gold do you have?");
            Console.ReadLine();
            playerGold = Convert.ToInt32(Console.ReadLine());
            if (playerGold >= itemCost)
            {
                Console.WriteLine("Item bought! Leftover money: " + playerGold);

                canAfford = true;
            }
            else
            {
                Console.WriteLine("Not enough gold to buy the item.");
            }
            return canAfford;
        }

        static int BonusScore()
        {
            //10. BonusScore
            int score;
            Console.WriteLine("Enter your score:");
            bool HasMultiplier = false;
            int chance;
            Random random = new Random();
            score = random.Next(0, 6);
            if (score > 2)
            {
                score *= 2;
                HasMultiplier = true;
            }
            return score;
        }

        static bool IsGameOver()
        {
            //11. IsGameOver
            int playerLives = 2;
            bool isGameOver = false;
            Random random = new Random();
            int Health = 3;
            int attackDamage = random.Next(1, 4);
            Health -= attackDamage;

            {
                if (Health <= 0)
                {
                    playerLives--;
                    Health = 3; // Reset health for next life
                }
                if (playerLives > 0 && Health > 0)
                {
                    Console.WriteLine("Game continues. Lives left: " + playerLives + ", Health: " + Health);
                }
                else
                {
                    Console.WriteLine("Game Over.");
                    isGameOver = true;
                }
                return isGameOver;
            }


        }

        static bool InvertBoolean(bool value)
        {
            //12. InvertBoolean
            value = true;
            Random chance = new Random();
            int change = chance.Next(0, 2);
            if (change == 1)
            { value = !value; }
            return value;

        }

        static int GetMin()
        {
            //13. GetMin
            int a;
            int b;
            Console.WriteLine("Enter two numbers to find the minimum:");
            Console.ReadLine();
            a = Convert.ToInt32(Console.ReadLine());
            b = Convert.ToInt32(Console.ReadLine());
            if (a < b)
            {
                return a;
            }
            else
            {
                return b;
            }
        }

        static bool IsWithibRange()
        {
            //14. IsWithinRange
            bool withinRange = false;
            int givenNumber;
            int min = 0;
            Random max = new Random();
            int maximum = max.Next(5, 16);
            Console.WriteLine("Enter a number to see if it is within the randomly generated range");
            Console.ReadLine();
            givenNumber = Convert.ToInt32(Console.ReadLine());

            if (givenNumber >= min && givenNumber <= maximum)
            {
                withinRange = true;
            }
            return withinRange;
        }

        static char GetGrade()
        {
            //15. GetGrade
            int score;
            char grade;
            Console.WriteLine("Enter your score to get your grade:");
            Console.ReadLine();
            score = Convert.ToInt32(Console.ReadLine());
            if (score >= 90)
            {
                grade = 'A';
            }
            else if (score >= 80)
            {
                grade = 'B';
            }
            else if (score >= 70)
            {
                grade = 'C';
            }
            else if (score >= 60)
            {
                grade = 'D';
            }
            else
            {
                grade = 'F';
            }
            return grade;
        }


        // LEVEL 2
        static bool HasCharacter()
        {
            //16. HasCharacter
            string inputString;
            char characterToFind = 'c';
            bool hasCharacter = false;
            Console.WriteLine("Enter a string");
            inputString = Console.ReadLine();
            inputString = inputString.ToLower(); // Convert to lowercase olmazsa patlıyor xdd
            if (inputString.IndexOf(characterToFind) >= 0)
            {
                hasCharacter = true;
                Console.WriteLine("The string contains the character 'c'.");
            }
            return hasCharacter;
        }

        static int HasOccurences(string text, char c)
        {
            //17. HasOccurences
            int occurenceCount = 0;

            foreach (char character in text)
            {
                if (character == c)
                {
                    occurenceCount++;
                }
            }
            Console.WriteLine($"The character '{c}' occurs {occurenceCount} times in the text.");
            return occurenceCount;
            

        }

        static bool IsPasswordValid(string password)
        {
            //18. IsPasswordValid
            bool isValid = false;
            if (password.Length >= 8 && password.Any(char.IsUpper) && password.Any(char.IsLower) && password.Any(char.IsDigit) && password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                isValid = true;
            }
            return isValid;
            // ch => !char.IsLetterOrDigit(ch) bu kısım özel karakter kontrolü için (wow)
        }

        static string GetGreeting(string PlayerName)
        {
            //19. GetGreeting
            string greeting = $"Welcome back, {PlayerName}.";
            return greeting;
        }

        static bool IsStringEmpty(string text)
        {
            //20. IsStringEmpty
            bool isEmpty = false;
            if (string.IsNullOrEmpty(text))
            {
                isEmpty = true;
                Console.WriteLine("The string is empty.");
            }
            return isEmpty;
        }

        static int SumUpTo(int n)
        //21. SumUpTo
        {
            for (int i = 1; i <= n; i++)
            {
                n += i;
            }
            return n;
        }

        static int CalculateFactorial(int n)
        {
            //22. CalculateFactorial
            int factorial = 1;
            for (int i = 1; i <= n; i++)
            {
                factorial *= i;
            }
            return factorial;
        }

        static string RepeatString(string text, int timesN)
        {
            //23. RepeatString
            for (int i = 1; i <= timesN; i++)
            {
                Console.Write(text);
            }
            return text;

        }

        static char GetFirstCharacter(string text)
        {
            //24. GetFirstCharacter
            text.ToLower();
            char FirstCharacter = text[0];
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException("''");
            }
            Console.WriteLine($"The first character is: {FirstCharacter}");
            return FirstCharacter;

        }

        static char GetLastCharacter(string text)
        {
            //25. GetLastCharacter
            text.ToLower();
            char LastCharacter = text[text.Length - 1];
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException("''");
            }
            Console.WriteLine($"The last character is: {LastCharacter}");
            return LastCharacter;

        }

        static string ConvertToUppercase(string text)
        {
            //26. ConvertToUppercase
            string upperText = text.ToUpper();
            Console.WriteLine(upperText);
            return upperText;
        }

        static bool AreStringsEqual(string a, string b)
        {
            //27. AreStringsEqual
            bool areEqual = false;
            if (a == b)
            {
                areEqual = true;
                Console.WriteLine("The strings are equal.");
            }
            return areEqual;
        }

        static int CountVowels(string text)
        {
            //28. CountVowels (case insensitive)
            int vowelCount = 0;
            foreach (char character in text.ToLower())
            {
                if ("aeiou".IndexOf(character) >= 0)
                {
                    vowelCount++;
                }
            }
            Console.WriteLine($"The number of vowels in the text is: {vowelCount}");
            return vowelCount;
        }

        static string ReverseString(string text)
        {
            //29. ReverseString
            char[] charArray = text.ToCharArray();
            Array.Reverse(charArray);
            string reversedText = new string(charArray);
            Console.WriteLine($"Reversed string: {reversedText}");
            return reversedText;
        }

        static int CalculatePower(int BaseNumber, int exponent)
        {
            //30. CalculatePower
            for (int i = 1; i <= exponent; i++)
            {
                BaseNumber = BaseNumber * BaseNumber;
            }
            Console.Write("The result is: " + BaseNumber);
            return BaseNumber;

        }


        // LEVEL 3.
        static int RunTimer(int duration)
        {
            //31. RunTimer. I will assume duration which you gave in the document to be seconds and not frames.
            int ticks = 0;
            while (duration >=0)
            {
                
                ticks = ticks + 1;
                duration -= 1;
            }
            Console.WriteLine("Total number of ticks: " + ticks);
            return ticks;
        }

        static int FindNextPowerOfTwo(int num)
        {
            //32. FindNextPowerOfTwo
            int powerOfTwo = 1;
            while (num > powerOfTwo)
            {
                powerOfTwo =powerOfTwo * 2;
            }
            Console.WriteLine(powerOfTwo);
            return powerOfTwo;
        }

        static void PrintNumbers(int n)
        {
            //33. PrintNumbers
            for (int i =1; i<=n; i++)
            {  Console.WriteLine(i); }
        }

        static void PrintCountdown(int start)
        {
            //34. PrintCountdown
            while (start > 0)
            {
                Console.WriteLine(start);
                start -= 1;
            }

            Console.WriteLine("Blast off!");
        }

        static void ReportHit(bool isHit, int damage)
        {
          //35. ReportHit
            isHit = true;
            if (isHit)
            {
                Console.WriteLine($"Player is hit for {damage}!");
            }
            else { Console.WriteLine("Player is safe"); }
        }


        static void PrintCharacterLine(char c, int count)
        {
            //36. PrintCharacterLine
        for (int i = 0; i < count; i++)
            {
                Console.Write(c);
            }
        }

        static void PrintEvenNumbers(int n)
        {
            // 37. PrintEvenNumbers
            for (int i = 2; i <= n; i+= 2)
            {
                Console.WriteLine(i);
            }
        }

        static void PrintStringChars(string text)
        {
            //38. PrintStringChars

            foreach (char c in text)
            {
                Console.WriteLine(c);
            }
        }

        static int SumOfEvens(int n)
        {
            //39. SumOfEvens
            int sum = 0;
            for (int i = 0; i <= n; i += 2)
            {
                sum = sum + i;
            }
            Console.WriteLine("Total sum is:" + sum);
            return sum;
        }

        static bool IsPrime(int n)
        {
            //40. IsPrime

            bool IsPrime = true;
          for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    IsPrime = false;
                    Console.Write("Number wasn't prime.");
                    return IsPrime;
                }
            }
            Console.Write("Number was prime.");
          return IsPrime;
        }

        static int GetDigitSum(int n)
        {
            //41. GetDigitSum
            int sum = 0;
            while (n > 0)
            {
                sum += n % 10; 
                n /= 10;       
            }
            Console.WriteLine("Total sum is " + sum);
            return sum;
        }

        static void PrintMultiplactionTable(int n)
        {
            // 42. PrintMultiplactionTable

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine(" ");
              for (int k = 1; k <= n; k++)
                {
                    Console.Write(i * k);
                    Console.Write(", ");
                }
            }
        }

        static bool IsPalindrome(string text)
        {
            //43. IsPalindrome
            //Dürüst oliyim ben yazamadım ve aklıma hiç gelmezdi bu birbirine yakınlaştırıp kontrol etme mantığı :P
            text = text.ToLower();

            int left = 0;
            int right = text.Length - 1;

            while (left < right)
            {
                if (text[left] != text[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }

        static void RollUntilSum(int targetSum)
        {
            //44. RollUntilSum
            //Şimdi şöyle bir şey var ben buna sonsuz sayı verebilirim ama zarların aralığı belli onun için büyük ihtimalle switch yazmam gerek ama emin değilim
           
            Random i = new Random();
            Random l = new Random();
            int die1 = 0;
            int die2 = 0;
            int sumofdie1anddie2 = die1 + die2;
            die1 = i.Next(0, 6);
            die2 = l.Next(0, 6);
            if (die1 == 0)
            { 
                die1 += 1;
            }
            if (die2 == 0)
            {
                die2 += 1;   
            }

           
            while (die1 + die2 != targetSum)
            {
                sumofdie1anddie2 = die1 + die2;
                Console.WriteLine(sumofdie1anddie2);
                die1 = i.Next(0, 6);
                die2 = l.Next(0, 6);
                
            }
            sumofdie1anddie2 = die1 + die2;
            Console.WriteLine(sumofdie1anddie2);
        }
        static string FizzBuzz(int n)
        {
            //45. FizzBuzz
            if (n % 3 == 0 && n % 5 == 0)
                return "FizzBuzz";
            else if (n % 3 == 0)
                return "Fizz";
            else if (n % 5 == 0)
                return "Buzz";
            else
                return n.ToString();
        }

        static void PrintNumbersReverse(int n)
        {
            //46. PrintNumbersReverse
            for (int i = n; i >= 1; i--)
            {
                Console.WriteLine(i);
            }
        }

        static void DrawBox(int width, int height)
        {
          //  47. DrawBox
            for (int i = 0; i < height; i++) 
            {
                for (int j = 0; j < width; j++) 
                {
                    Console.Write("*");
                }
                Console.WriteLine(); 
            }
        }

        static int Fibonacci(int n)
        {
            //48. Fibonacci (kendim yapamadım ama mantıklı yaptığı burada)
            if (n <= 0) return 0;
            if (n == 1) return 1;

            int a = 0, b = 1, c = 0;

            for (int i = 2; i <= n; i++)
            {
                c = a + b;
                a = b;
                b = c;
            }

            return b;
        }

        static void PrintHealthBar(int health)
        {
            //49. PrintHealthBar
            for (int i = 0; i < health; i++)
            {
                Console.Write("#");
            }
            Console.WriteLine(); 
        }


        static int SimpleWordCount(string text)
        {
            //50. SimpleWordCount
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            string[] words = text.Split(' ');
            return words.Length;
        }

        static void Main(string[] args)
        {
        
        }
    }
       
}

