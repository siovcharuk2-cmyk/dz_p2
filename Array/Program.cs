namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rand = new Random();

            //// ===== TASK 1 =====
            //int[] arr = new int[10];
            //int odd = 0,
            //    even = 0,
            //    unique = 0;
            //for (int i = 0; i < arr.Length; i++)
            //    arr[i] = rand.Next(-5, 5);

            //foreach (int i in arr)
            //{
            //    if (i == 0) unique++;
            //    else if (i % 2 == 0) even++;
            //    else  odd++;
            //    Console.Write(i + " ");
            //}
            //Console.WriteLine();

            //Console.WriteLine("Парних: " + even);
            //Console.WriteLine("Непарних: " + odd);
            //Console.WriteLine("Унікальних: " + unique);


            //// ===== TASK 2 =====
            //int[] arr = new int[10];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = rand.Next(-5, 5);
            //    Console.Write(arr[i] + " ");
            //}
            //Console.WriteLine();

            //Console.WriteLine("Введіть число: ");
            //int number = Convert.ToInt32(Console.ReadLine());
            //int countLessThan = 0;

            //foreach (int i in arr)
            //{
            //    if (i < number)
            //        countLessThan++;
            //}

            //Console.WriteLine("К-сть значень: " + countLessThan);


            //// ===== TASK 3 =====
            //int[] arr = new int[20];
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    arr[i] = rand.Next(5);
            //    Console.Write(arr[i] + " ");
            //}
            //Console.WriteLine();

            //Console.Write("Введіть перше число: ");
            //int num1 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введіть друге число: ");
            //int num2 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введіть третє число: ");
            //int num3 = Convert.ToInt32(Console.ReadLine());

            //int count = 0;
            //for (int i = 0; i < arr.Length - 2; i++)
            //{
            //    if (arr[i] == num1 && arr[i + 1] == num2 && arr[i + 2] == num3)
            //        count++;
            //}

            //Console.WriteLine("К-сть: " + count);


            //// ===== TASK 4 =====
            //Console.Write("Введіть розмір 1 масиву: ");
            //int size1 = Convert.ToInt32(Console.ReadLine());
            //Console.Write("Введіть розмір 2 масиву: ");
            //int size2 = Convert.ToInt32(Console.ReadLine());

            //int[] arr1 = new int[size1];
            //int[] arr2 = new int[size2];

            //for (int i = 0; i < size1; i++)
            //{
            //    arr1[i] = rand.Next(10);
            //    Console.Write(arr1[i] + " ");
            //}
            //Console.WriteLine();

            //for (int i = 0; i < size2; i++)
            //{
            //    arr2[i] = rand.Next(10);
            //    Console.Write(arr2[i] + " ");
            //}
            //Console.WriteLine();

            //int index = 0;
            //int[] arr3 = new int[size1 < size2 ? size1 : size2];
            //for (int i = 0; i < size1; i++) 
            //{
            //    for (int j = 0; j < size2; j++)
            //    {
            //        if (arr1[i] == arr2[j])
            //        {
            //            bool exists = false;
            //            for (int k = 0; k < index; k++)
            //            {
            //                if (arr3[k] == arr1[i])
            //                {
            //                    exists = true;
            //                    break;
            //                }
            //            }

            //            if (!exists)
            //                arr3[index++] = arr1[i];
            //            break;
            //        }
            //    }
            //}
            //int[] finalArr = new int[index];
            //for (int i = 0; i < index; i++)
            //    finalArr[i] = arr3[i];

            //foreach (int i in finalArr)
            //    Console.Write(i + " ");


            //// ===== TASK 5 =====
            //int[,] arr = new int[5, 5];
            //for (int i = 0; i < 5; i++)
            //{
            //    for (int j = 0; j < 5; j++) 
            //    {
            //        arr[i, j] = rand.Next(30);
            //        Console.Write($"{ arr[i, j], 3}");
            //    }
            //    Console.WriteLine();
            //}
            //Console.WriteLine();

            //int min = arr[0, 0];
            //int max = arr[0, 0];

            //foreach (int i in arr)
            //{
            //    if (i < min)
            //        min = i;
            //    if (i > max)
            //        max = i;
            //}

            //Console.WriteLine("Максимум: " + max);
            //Console.WriteLine("Мінімум: " + min);


            //// ===== TASK 6 =====
            //Console.Write("Введіть речення: ");
            //string? line = Console.ReadLine();
            //if (line == null) return;

            //int count = 1;
            //foreach(char c in line)
            //{
            //    if(c == ' ') count++;
            //}

            //Console.WriteLine(count);


            //// ===== TASK 7 =====
            //Console.Write("Введіть речення: ");
            //string? line = Console.ReadLine();
            //if (line == null) return;

            //string[] words = line.Split(' ');
            //string[] reversedWords = new string[words.Length];

            //for (int i = 0; i < reversedWords.Length; i++)
            //    reversedWords[i] = new string(words[i].Reverse().ToArray());

            //Console.WriteLine(string.Join(' ', reversedWords));


            //// ===== TASK 8 =====
            //Console.Write("Введіть речення: ");
            //string? line = Console.ReadLine();
            //if (line == null) return;

            //string vowelLetters = "aeiouy";
            //int count = 0;
            //foreach(char c in line)
            //{
            //    if (vowelLetters.Contains(c))
            //        count++;
            //}

            //Console.WriteLine(count);


            //// ===== TASK 9 =====
            //Console.Write("Введіть речення: ");
            //string? line = Console.ReadLine();
            //if (line == null) return;
            //Console.Write("Введіть слово для пошуку: ");
            //string? word = Console.ReadLine();
            //if(word == null) return;

            //int count = line.Split(word).Length - 1;
            //Console.WriteLine(count);


            //// ===== TASK 10 =====
            //if (args.Length == 0)
            //{
            //    Console.WriteLine("Передайте рядок як аргумент");
            //    return;
            //}

            //char[] characters = args[0].ToCharArray();

            //Permute(characters, 0, characters.Length - 1);


            //// ===== TASK 11 =====
            //if (args.Length == 0)
            //{
            //    Console.WriteLine("Передайте рядок як аргумент");
            //    return;
            //}

            //string? line = string.Join(' ', args);
            //if (line == null) return;

            //Dictionary<char, int> count = new Dictionary<char, int>();

            //foreach(char c in line)
            //{
            //    if(count.ContainsKey(c)) count[c]++;
            //    else count[c] = 1;
            //}

            //foreach (KeyValuePair<char, int> pair in count)
            //    Console.WriteLine(pair.Key + ": " + pair.Value);
        }

        static void Permute(char[] arr, int left, int right)
        {
            if (left == right)
                Console.WriteLine(new string(arr));
            else
            {
                for (int i = left; i <= right; i++)
                {
                    Swap(ref arr[left], ref arr[i]);
                    Permute(arr, left + 1, right);
                    Swap(ref arr[left], ref arr[i]);
                }
            }
        }

        static void Swap(ref char a, ref char b)
        {
            char temp = a;
            a = b;
            b = temp;
        }
    }
}
