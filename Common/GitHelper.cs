using System.Diagnostics;

namespace CSharpPracticum.Common;

public static class GitHelper
{
    public static void RunReadOnly(string arguments)
    {
        try
        {
            ProcessStartInfo psi = new ProcessStartInfo("git", arguments)
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using Process process = Process.Start(psi);
            if (process == null)
            {
                Console.WriteLine("Не удалось запустить git.");
                return;
            }

            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrWhiteSpace(output)) Console.WriteLine(output.TrimEnd());
            if (!string.IsNullOrWhiteSpace(error)) Console.WriteLine(error.TrimEnd());
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Git недоступен: {ex.Message}");
        }
    }
}