using Bogus;
using Bogus.Extensions.Brazil;
using FluentAssertions;
using Jabuticaba;
using Xunit;

namespace JabuticabaTests
{
    public class CnpjTest
    {
        [Fact]
        public void DeveCriarCnpjComMascara()
        {
            // Arrange
            Faker faker;
            int gerar = 100;
            int inc = 0;

            do
            {
                inc++;
                faker = new("pt_BR");
                // Act
                Cnpj cnpj = faker.Company.Cnpj();

                // Assert
                cnpj.EValido.Should().BeTrue();
                cnpj.Erro.Should().BeNull();

            } while (inc < gerar);
        }

        [Fact]
        public void DeveCriarCnpjSemMascara()
        {
            // Arrange
            Faker faker;
            int gerar = 100;
            int inc = 0;

            do
            {
                inc++;
                faker = new("pt_BR");

                // Act
                Cnpj cnpj = faker.Company.Cnpj(includeFormatSymbols: false);

                // Assert
                cnpj.EValido.Should().BeTrue();
                cnpj.Erro.Should().BeNull();

            } while (inc < gerar);
        }

        [Fact]
        public void DeveSerInvalidoQuandoCnpjContiverCaractereNaoPermitido()
        {
            Cnpj cnpj = "2.055.097/0001-6a";

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should()
                .BeEquivalentTo("Um CNPJ deve conter apenas números e letras maiúsculas. O valor 'a' foi encontrado na posição '17'. CNPJ informado: 2.055.097/0001-6a");
        }

        [Fact]
        public void DeveSerInvalidoQuanCnpjForMenorDoQue14Digitos()
        {
            Cnpj cnpj = "02.055.097/0001-6";

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should()
                .BeEquivalentTo("O CNPJ deve ter 14 dígitos. 13 dígitos foram informados");
        }

        [Fact]
        public void DeveSerInvalidoQuanCnpjForMaiorDoQue14Digitos()
        {
            Cnpj cnpj = "02.055.097/0001-656";

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should()
                .BeEquivalentTo("O CNPJ deve ter 14 dígitos. 15 dígitos foram informados");
        }

        [Fact]
        public void DeveSerInvalidoQuandoPrimeiroDigitoEhInvalido()
        {

            Cnpj cnpj = "02.055.097/0001-05";

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should()
               .BeEquivalentTo("O CNPJ 02.055.097/0001-05 é inválido.");
        }

        [Fact]
        public void DeveSerInvalidoQuandoSegundoDigitoEhInvalido()
        {
            Cnpj cnpj = "02.055.097/0001-60";

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should()
                .BeEquivalentTo("O CNPJ 02.055.097/0001-60 é inválido.");
        }


        [Fact]
        public void DeveSerInvalidoQuandoCnpjEhNulo()
        {
            Cnpj cnpj = null;
            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should()
                .BeEquivalentTo("O CNPJ não pode ser nulo.");
        }

        // Casos publicados pela Receita Federal no código de referência do CNPJ alfanumérico.
        [Theory]
        [InlineData("12.ABC.345/01DE-35")]
        [InlineData("12ABC34501DE35")]
        [InlineData("1345C3A5000106")]
        [InlineData("R55231B3000757")]
        [InlineData("ABCDEFGHIJKL80")]
        [InlineData("90.021.382/0001-22")]
        [InlineData("90.025.255/0001-00")]
        [InlineData("90.024.420/0001-09")]
        [InlineData("00000000000191")]
        public void DeveSerValidoConformeReceitaFederal(string valor)
        {
            Cnpj cnpj = valor;

            cnpj.EValido.Should().BeTrue();
            cnpj.Erro.Should().BeNull();
            cnpj.ToString().Should().Be(valor);
        }

        [Theory]
        [InlineData("")]
        [InlineData("'!@#$%&*-_=+^~")]
        [InlineData("$0123456789ABC")]
        [InlineData("0123456?789ABC")]
        [InlineData("0123456789ABC#")]
        [InlineData("12.ABc.345/01DE-35")]
        [InlineData("1345c3A5000106")]
        [InlineData("R55231B3000700")]
        [InlineData("ABCDEFGHIJKL81")]
        [InlineData("0000000000019")]
        [InlineData("000000000001911")]
        [InlineData("00000000000192")]
        [InlineData("00000000000000")]
        [InlineData("00.000.000/0000-00")]
        public void DeveSerInvalidoConformeReceitaFederal(string valor)
        {
            Cnpj cnpj = valor;

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should().NotBeNullOrEmpty();
        }

        [Theory]
        [InlineData("0000000000019L")]
        [InlineData("000000000001P1")]
        public void DeveSerInvalidoQuandoDigitoVerificadorNaoForNumerico(string valor)
        {
            Cnpj cnpj = valor;

            cnpj.EValido.Should().BeFalse();
            cnpj.Erro.Should().Be("Os dígitos verificadores do CNPJ devem ser numéricos.");
        }
    }
}
