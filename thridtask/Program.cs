using System;
using System.Text;

Console.Write("Введіть початковий рядок: ");
string original = Console.ReadLine();
Console.Write("Введіть рядок для вставки: ");
string toInsert = Console.ReadLine();
Console.Write("Введіть індекс (позицію): ");
int index = int.Parse(Console.ReadLine());
string task1Result = original.Insert(index, toInsert);
Console.WriteLine($"Результат Task 1: {task1Result}");


Console.Write("Введіть рядок для перевірки на паліндром: ");
string palindromeText = Console.ReadLine().ToLower();
string cleaned = "";
for (int i = 0; i < palindromeText.Length; i++)
{
    if (char.IsLetterOrDigit(palindromeText[i]))
    {
        cleaned += palindromeText[i];
    }
}
string reversed = "";
for (int i = cleaned.Length - 1; i >= 0; i--)
{
    reversed += cleaned[i];
}
bool isPalindrome = (cleaned == reversed);
Console.WriteLine($"Результат Task 2: {isPalindrome}");


Console.Write("Введіть текст для підрахунку відсотків літер: ");
string textForPercent = Console.ReadLine();
int totalChars = textForPercent.Length;
int upperCount = 0;
int lowerCount = 0;
for (int i = 0; i < totalChars; i++)
{
    if (char.IsUpper(textForPercent[i])) upperCount++;
    if (char.IsLower(textForPercent[i])) lowerCount++;
}
double upperPercentage = (double)upperCount / totalChars * 100;
double lowerPercentage = (double)lowerCount / totalChars * 100;
Console.WriteLine($"Результат: Загалом: {totalChars}, Великі: {upperPercentage:F2}%, Малі: {lowerPercentage:F2}%");


Console.Write("Введіть слова через пробіл для масиву: ");
string[] wordsArray = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
Console.Write("Введіть цільову довжину слова: ");
int targetLength = int.Parse(Console.ReadLine());
for (int i = 0; i < wordsArray.Length; i++)
{
    if (wordsArray[i].Length == targetLength)
    {
        wordsArray[i] = wordsArray[i].Substring(0, targetLength - 3) + "$";
    }
}
Console.WriteLine($"Результат: {string.Join(", ", wordsArray)}");


Console.Write("Введіть текст: ");
string textForWord = Console.ReadLine();
Console.Write("Введіть номер слова: ");
int wordNumber = int.Parse(Console.ReadLine());
string[] wordsSplit = textForWord.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
if (wordNumber > 0 && wordNumber <= wordsSplit.Length)
{
    string targetWord = wordsSplit[wordNumber - 1];
    Console.WriteLine($"Результат: Перша буква — '{targetWord[0]}'");
}
else
{
    Console.WriteLine("Результат: Слово не знайдене.");
}


Console.Write("Введіть рядок із довільною кількістю пробілів: ");
string messyString = Console.ReadLine();
string[] wordsToStar = messyString.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
string task6Result = string.Join("*", wordsToStar);
Console.WriteLine($"Результат: {task6Result}");


StringBuilder sb = new StringBuilder();
Console.WriteLine("Вводьте слова по одному (для завершення введіть слово з крапкою вкінці):");
while (true)
{
    string input = Console.ReadLine();
    if (input.EndsWith("."))
    {
        sb.Append(input);
        break;
    }
    else
    {
        sb.Append(input).Append(", ");
    }
}
Console.WriteLine($"Результат: {sb.ToString()}");