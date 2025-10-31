using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _8._11
{
    class Program
    {
        static int Main(string[] args)
        {
            Console.WriteLine("Введите путь к исполняемому файлу дочернего процесса:");
            string executablePath = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(executablePath))
            {
                Console.WriteLine("Путь не указан. Завершение.");
                return 1;
            }

            Console.WriteLine("Введите аргументы (если нет — нажмите Enter):");
            string arguments = Console.ReadLine();

            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = executablePath,
                    Arguments = arguments,
                    UseShellExecute = false, 
                    RedirectStandardOutput = false,
                    RedirectStandardError = false,
                    CreateNoWindow = true
                };

                using (var process = new Process { StartInfo = startInfo, EnableRaisingEvents = false })
                {
                    Console.WriteLine("Запуск дочернего процесса...");
                    process.Start();

                    Console.WriteLine("Ожидание завершения...");
                    process.WaitForExit();

                    int exitCode = process.ExitCode;
                    Console.WriteLine($"Дочерний процесс завершился. Код выхода: {exitCode}");
                    return exitCode;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при запуске дочернего процесса: {ex.Message}");
                return 2;
            }
        }
    }
}
