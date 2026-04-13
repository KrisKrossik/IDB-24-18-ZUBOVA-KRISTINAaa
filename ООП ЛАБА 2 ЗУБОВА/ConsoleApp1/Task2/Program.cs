using System;
using System.Net.Http;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Версия 1: Синхронное выполнение запросов ===\n");

        string[] адреса = {
            "https://jsonplaceholder.typicode.com/posts/1",
            "https://jsonplaceholder.typicode.com/users/1",
            "https://jsonplaceholder.typicode.com/todos/1"
        };

        Stopwatch таймер = Stopwatch.StartNew();

        using (HttpClient клиент = new HttpClient())
        {
            for (int i = 0; i < адреса.Length; i++)
            {
                Console.WriteLine($"Отправка запроса к серверу {i + 1}...");

                try
                {
                    
                    HttpResponseMessage ответ = клиент.GetAsync(адреса[i]).Result;

               
                    if (!ответ.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"ОШИБКА: Сервер вернул статус {ответ.StatusCode} ({ответ.ReasonPhrase})");
                        
                        return;
                    }

                   
                    string контент = ответ.Content.ReadAsStringAsync().Result;
                    Console.WriteLine($"Ответ от сервера {i + 1} (JSON):");
                    Console.WriteLine(контент + "\n");
                }
                catch (Exception эксепшн)
                {
                    Console.WriteLine($"Критическая ошибка сети: {эксепшн.Message}");
                    return;
                }
            }
        }

        таймер.Stop();
        Console.WriteLine($"--- ИТОГ ---");
        Console.WriteLine($"Общее время работы всех запросов: {таймер.ElapsedMilliseconds} мс");
        Console.ReadLine();
    }
}