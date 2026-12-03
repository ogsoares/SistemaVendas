using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SistemaVendas
{
    public class Rotinas
    {
        public static Boolean ValidaCPF(string cpf)
        {
            int soma = 0, resto, dig;
            //retiro caracteres ". / -"
            cpf = cpf.Replace(".", "").Replace("-", "").Replace("/", "");
            //verifico se sobrou 11 caracteres
            if (cpf.Length != 11)
                return false;

            //verificação do primeiro dígito
            for (int i = 0; i < 9; i++)
            {
                soma += int.Parse(cpf[i].ToString()) * (10 - i);
            }
            //verifico o resto da divisao da soma por 11
            resto = soma % 11;
            //se resto = 0 ou resto = 1 --> digito = 0
            if (resto < 2)
            {
                dig = 0;
            }
            else
            {
                dig = 11 - resto;
            }
            if (dig.ToString() != cpf[9].ToString())
                return false;
            //se chegou até aqui verifico o segundo dígito
            soma = 0;
            for (int i = 0; i < 10; i++)
            {
                soma += int.Parse(cpf[i].ToString()) * (11 - i);
            }
            //verifico o resto da divisao da soma por 11
            resto = soma % 11;
            //se resto = 0 ou resto = 1 --> digito = 0
            if (resto < 2)
            {
                dig = 0;
            }
            else
            {
                dig = 11 - resto;
            }
            if (dig.ToString() != cpf[10].ToString())
                return false;
            else
                return true;

        }
        public static bool ValidarEmail(string email)
        {
            // E-mail vazio ou só com espaços não é válido
            if (string.IsNullOrWhiteSpace(email))
                return false;

            email = email.Trim();

            // Padrão: usuario@dominio.extensao
            // [^@\s]+  -> um ou mais caracteres que não sejam @ nem espaço
            // @        -> exatamente um arroba
            // \.       -> um ponto antes da extensão (ex.: .com, .br)
            string padrao = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, padrao);
        }
    }
}
