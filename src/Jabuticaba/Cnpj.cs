using System;
using System.Runtime.CompilerServices;

namespace Jabuticaba
{
    public struct Cnpj
    {
        private const int Tamanho = 14;

        private string _cnpj;
        public bool EValido { get; private set; }
        public string Erro { get; private set; }

        private Cnpj(string cnpj)
        {
            Erro = null;
            _cnpj = cnpj;
            EValido = true;
            Validar();
        }

        public static implicit operator Cnpj(string cnpj)
            => new Cnpj(cnpj);

        public override string ToString()
            => _cnpj;

        private void Validar()
        {
            if (_cnpj is null)
            {
                Invalidar("O CNPJ não pode ser nulo.");
                return;
            }

            Span<int> valores = stackalloc int[Tamanho];

            if (!ExtrairValores(valores))
                return;

            // Os dígitos verificadores são sempre numéricos.
            if (valores[12] > 9 || valores[13] > 9)
            {
                Invalidar("Os dígitos verificadores do CNPJ devem ser numéricos.");
                return;
            }

            ValidarDigitosVerificadores(valores);
        }

        /// <summary>
        /// Percorre o CNPJ uma única vez, ignorando a máscara. O valor de cada caractere é o
        /// seu código ASCII menos 48, conforme a regra da Receita Federal: '0' = 0 e 'A' = 17.
        /// </summary>
        private bool ExtrairValores(Span<int> valores)
        {
            string cnpj = _cnpj;
            int contador = 0;

            for (int i = 0; i < cnpj.Length; i++)
            {
                char c = cnpj[i];

                if (char.IsAsciiDigit(c) || char.IsAsciiLetterUpper(c))
                {
                    if (contador < valores.Length)
                        valores[contador] = c - '0';
                    contador++;
                }
                else if (c is not ('.' or '/' or '-'))
                {
                    InvalidarCaractere(i);
                    return false;
                }
            }

            if (contador != Tamanho)
            {
                InvalidarTamanho(contador);
                return false;
            }

            return true;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private void ValidarDigitosVerificadores(Span<int> cnpj)
        {
            int primeiraSoma =
                cnpj[0] * 5 +
                cnpj[1] * 4 +
                cnpj[2] * 3 +
                cnpj[3] * 2 +
                cnpj[4] * 9 +
                cnpj[5] * 8 +
                cnpj[6] * 7 +
                cnpj[7] * 6 +
                cnpj[8] * 5 +
                cnpj[9] * 4 +
                cnpj[10] * 3 +
                cnpj[11] * 2;

            int segundaSoma =
                cnpj[0] * 6 +
                cnpj[1] * 5 +
                cnpj[2] * 4 +
                cnpj[3] * 3 +
                cnpj[4] * 2 +
                cnpj[5] * 9 +
                cnpj[6] * 8 +
                cnpj[7] * 7 +
                cnpj[8] * 6 +
                cnpj[9] * 5 +
                cnpj[10] * 4 +
                cnpj[11] * 3 +
                cnpj[12] * 2;

            // A soma só é zero quando os 12 primeiros caracteres são zero (CNPJ zerado).
            if (primeiraSoma == 0 ||
                cnpj[12] != CalcularDigito(primeiraSoma) ||
                cnpj[13] != CalcularDigito(segundaSoma))
            {
                InvalidarDigitos();
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int CalcularDigito(int soma)
        {
            int mod = soma % 11;
            return mod < 2 ? 0 : 11 - mod;
        }

        // As mensagens ficam fora do caminho principal para mantê-lo pequeno.
        private void Invalidar(string erro)
        {
            EValido = false;
            Erro = erro;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InvalidarCaractere(int posicao)
            => Invalidar($"Um CNPJ deve conter apenas números e letras maiúsculas. O valor '{_cnpj[posicao]}' foi encontrado na posição '{posicao + 1}'. CNPJ informado: {_cnpj}");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InvalidarTamanho(int contador)
            => Invalidar($"O CNPJ deve ter 14 dígitos. {contador} dígitos foram informados");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void InvalidarDigitos()
            => Invalidar($"O CNPJ {_cnpj} é inválido.");
    }
}
