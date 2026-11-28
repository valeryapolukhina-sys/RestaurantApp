using System;

namespace RestaurantApp
{
    public static class CaesarCipher
    {
        private const string RussianAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюя";
        private const string EnglishAlphabet = "abcdefghijklmnopqrstuvwxyz";

        // Метод шифрования (сдвиг вперед)
        public static string Encrypt(string text, int shift)
        {
            if (string.IsNullOrEmpty(text)) return text;

            string result = "";
            foreach (char c in text)
            {
                // Если буква русская
                int indexRus = RussianAlphabet.IndexOf(char.ToLower(c));
                if (indexRus >= 0)
                {
                    int newIndex = (indexRus + shift) % RussianAlphabet.Length;
                    if (newIndex < 0) newIndex += RussianAlphabet.Length;
                    char newChar = RussianAlphabet[newIndex];
                    result += char.IsUpper(c) ? char.ToUpper(newChar) : newChar;
                }
                // Если буква английская
                else
                {
                    int indexEng = EnglishAlphabet.IndexOf(char.ToLower(c));
                    if (indexEng >= 0)
                    {
                        int newIndex = (indexEng + shift) % EnglishAlphabet.Length;
                        if (newIndex < 0) newIndex += EnglishAlphabet.Length;
                        char newChar = EnglishAlphabet[newIndex];
                        result += char.IsUpper(c) ? char.ToUpper(newChar) : newChar;
                    }
                    else
                    {
                        result += c; // Цифры и пробелы не трогаем
                    }
                }
            }
            return result;
        }

        // Метод дешифрования (сдвиг назад)
        public static string Decrypt(string text, int shift)
        {
            return Encrypt(text, -shift);
        }
    }
}