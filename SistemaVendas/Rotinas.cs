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

            if (string.IsNullOrWhiteSpace(cpf))
                return false;

            cpf = Regex.Replace(cpf, @"[^\d]", "");

            if (cpf.Length != 11)
                return false;

            if (new string(cpf[0], 11) == cpf)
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
    }
}
