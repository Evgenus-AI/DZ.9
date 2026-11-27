
using System;

// Интерфейс, определяющий методы шифрования и дешифрования
interface ICipher
{
    string encode(string text);
    string decode(string text);
}

// Первый шифр: сдвиг каждой буквы на одну позицию
class ACipher : ICipher
{
    private string upperAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private string lowerAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    // Шифрование
    public string encode(string text)
    {
        string result = "";

        for (int i = 0; i < text.Length; i++)
        {
            char symbol = text[i];
            bool found = false;

            // Проверяем заглавные буквы
            for (int j = 0; j < upperAlphabet.Length; j++)
            {
                if (symbol == upperAlphabet[j])
                {
                    // Сдвигаем букву на одну позицию вперед
                    int nextIndex = (j + 1) % upperAlphabet.Length;
                    result += upperAlphabet[nextIndex];
                    found = true;
                    break;
                }
            }

            // Проверяем строчные буквы
            if (!found)
            {
                for (int j = 0; j < lowerAlphabet.Length; j++)
                {
                    if (symbol == lowerAlphabet[j])
                    {
                        int nextIndex = (j + 1) % lowerAlphabet.Length;
                        result += lowerAlphabet[nextIndex];
                        found = true;
                        break;
                    }
                }
            }

            // Если символ не является буквой, оставляем его
            if (!found)
            {
                result += symbol;
            }
        }

        return result;
    }

    // Дешифрование
    public string decode(string text)
    {
        string result = "";

        for (int i = 0; i < text.Length; i++)
        {
            char symbol = text[i];
            bool found = false;

            // Проверяем заглавные буквы
            for (int j = 0; j < upperAlphabet.Length; j++)
            {
                if (symbol == upperAlphabet[j])
                {
                    // Сдвигаем букву на одну позицию назад
                    int previousIndex = (j - 1 + upperAlphabet.Length)
                                        % upperAlphabet.Length;

                    result += upperAlphabet[previousIndex];
                    found = true;
                    break;
                }
            }

            // Проверяем строчные буквы
            if (!found)
            {
                for (int j = 0; j < lowerAlphabet.Length; j++)
                {
                    if (symbol == lowerAlphabet[j])
                    {
                        int previousIndex = (j - 1 + lowerAlphabet.Length)
                                            % lowerAlphabet.Length;

                        result += lowerAlphabet[previousIndex];
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                result += symbol;
            }
        }

        return result;
    }
}

// Второй шифр: замена буквы на противоположную
class BCipher : ICipher
{
    private string upperAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
    private string lowerAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";

    // Шифрование
    public string encode(string text)
    {
        string result = "";

        for (int i = 0; i < text.Length; i++)
        {
            char symbol = text[i];
            bool found = false;

            // Ищем букву в заглавном алфавите
            for (int j = 0; j < upperAlphabet.Length; j++)
            {
                if (symbol == upperAlphabet[j])
                {
                    // Берем букву с противоположной позиции
                    result += upperAlphabet[upperAlphabet.Length - 1 - j];
                    found = true;
                    break;
                }
            }

            // Ищем букву в строчном алфавите
            if (!found)
            {
                for (int j = 0; j < lowerAlphabet.Length; j++)
                {
                    if (symbol == lowerAlphabet[j])
                    {
                        result += lowerAlphabet[lowerAlphabet.Length - 1 - j];
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                result += symbol;
            }
        }

        return result;
    }

    // Дешифрование
    public string decode(string text)
    {
        // При таком шифровании повторная замена
        // возвращает исходный текст
        return encode(text);
    }
}

class Program
{
    static void Main(string[] args)
    {
        ACipher cipherA = new ACipher();
        BCipher cipherB = new BCipher();

        string text = "Привет, Мир!";

        Console.WriteLine("Исходный текст: " + text);

        // Работа первого шифра
        string encryptedA = cipherA.encode(text);
        string decryptedA = cipherA.decode(encryptedA);

        Console.WriteLine("\nШифр ACipher:");
        Console.WriteLine("Зашифрованный текст: " + encryptedA);
        Console.WriteLine("Расшифрованный текст: " + decryptedA);

        // Работа второго шифра
        string encryptedB = cipherB.encode(text);
        string decryptedB = cipherB.decode(encryptedB);

        Console.WriteLine("\nШифр BCipher:");
        Console.WriteLine("Зашифрованный текст: " + encryptedB);
        Console.WriteLine("Расшифрованный текст: " + decryptedB);
    }
}
