using System;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using TextCopy; // Biblioteca para acesso à área de transferência

// Autor do Projeto: Ricardo Fiorini Cuato

namespace PasswordGenerator
{
    class Program
    {
        // Conjuntos de caracteres para a geração da senha
        private const string LowercaseChars = "abcdefghijklmnopqrstuvwxyz";
        private const string UppercaseChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string NumericChars = "0123456789";
        private const string SymbolChars = "!@#$%^&*()-_=+[]{}|;:,.<>?";

        // Instância de Random para ser reutilizada
        private static readonly Random random = new Random();

        static void Main(string[] args)
        {
            Console.WriteLine("=====================================");
            Console.WriteLine("     Gerador de Senhas Fortes C#     ");
            Console.WriteLine("=====================================");
            Console.WriteLine("Autor: Ricardo Fiorini Cuato");
            Console.WriteLine();

            while (true)
            {
                // 1. Obter os critérios do usuário
                int length = GetPasswordLength();
                bool includeUppercase = GetYesNoChoice("Incluir letras maiúsculas? (S/N): ");
                bool includeNumbers = GetYesNoChoice("Incluir números? (S/N): ");
                bool includeSymbols = GetYesNoChoice("Incluir símbolos? (S/N): ");

                // 2. Gerar a senha
                string password = GeneratePassword(length, includeUppercase, includeNumbers, includeSymbols);
                Console.WriteLine("\n-------------------------------------");
                Console.WriteLine($"Sua senha gerada é: {password}");
                Console.WriteLine("-------------------------------------");

                // 3. Oferecer para copiar para a área de transferência
                if (GetYesNoChoice("\nDeseja copiar a senha para a área de transferência? (S/N): "))
                {
                    try
                    {
                        ClipboardService.SetText(password);
                        Console.WriteLine("Senha copiada com sucesso!");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Não foi possível copiar para a área de transferência: {ex.Message}");
                    }
                }

                // 4. Perguntar se deseja continuar
                if (!GetYesNoChoice("\nDeseja gerar outra senha? (S/N): "))
                {
                    break;
                }
                Console.WriteLine();
            }

             Console.WriteLine("\nObrigado por usar o gerador de senhas!");
        }

        // Método para obter um comprimento de senha válido do usuário
        private static int GetPasswordLength()
        {
            int length;
            while (true)
            {
                Console.Write("Digite o tamanho da senha (mínimo 8): ");
                if (int.TryParse(Console.ReadLine(), out length) && length >= 8)
                {
                    return length;
                }
                Console.WriteLine("Tamanho inválido. Por favor, insira um número igual ou maior que 8.");
            }
        }

        // Método auxiliar para obter uma resposta Sim/Não
        private static bool GetYesNoChoice(string prompt)
        {
            Console.Write(prompt);
            string response = (Console.ReadLine() ?? "").Trim().ToUpper();
            return response == "S";
        }

        // Lógica principal de geração de senha
        private static string GeneratePassword(int length, bool includeUppercase, bool includeNumbers, bool includeSymbols)
        {
            var passwordChars = new List<char>();
            var charPool = new StringBuilder(LowercaseChars);

            // Garante que a senha terá pelo menos um de cada tipo selecionado
            passwordChars.Add(LowercaseChars[random.Next(LowercaseChars.Length)]);

            if (includeUppercase)
            {
                charPool.Append(UppercaseChars);
                passwordChars.Add(UppercaseChars[random.Next(UppercaseChars.Length)]);
            }
            if (includeNumbers)
            {
                charPool.Append(NumericChars);
                passwordChars.Add(NumericChars[random.Next(NumericChars.Length)]);
            }
            if (includeSymbols)
            {
                charPool.Append(SymbolChars);
                passwordChars.Add(SymbolChars[random.Next(SymbolChars.Length)]);
            }

            // Preenche o resto da senha com caracteres aleatórios do "bolo" completo
            for (int i = passwordChars.Count; i < length; i++)
            {
                passwordChars.Add(charPool[random.Next(charPool.Length)]);
            }

            // Embaralha a lista de caracteres para garantir que os primeiros caracteres não sejam previsíveis
            return new string(passwordChars.OrderBy(c => random.Next()).ToArray());
        }
    }
}