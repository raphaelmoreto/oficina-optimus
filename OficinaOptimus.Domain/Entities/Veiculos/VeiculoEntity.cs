using Dapper.Contrib.Extensions;
using OficinaOptimus.Domain.Entities._base;
using OficinaOptimus.Domain.Validations;

namespace OficinaOptimus.Domain.Entities.Veiculos
{
    [Table("Veiculos")]
    public class VeiculoEntity : BaseEntity<VeiculoEntity>
    {
        public string Chassi { get; private set; } = string.Empty;

        public int Ano_Fabricacao { get; private set; }

        public string Placa { get; private set; } = string.Empty;

        public int Fk_Cliente { get; private set; }

        public int Fk_Cor {  get; private set; }

        public int Fk_Modelo { get; private set; }

        public bool Ativo { get; private set; } = true;

        /*---------------------------------------------------------------------------------------------------------------------------------------*/

        // NÃO SÃO COLUNAS DA TABELA "Veiculos": VÊM DO "JOIN" E SÓ SERVEM PARA MOSTRAR NA TELA
        // [Write(false)]: O DAPPER.CONTRIB IGNORA NO INSERT E NO UPDATE
        [Write(false)]
        public string ClienteNome { get; private set; } = string.Empty;

        [Write(false)]
        public string Cor { get; private set; } = string.Empty;

        [Write(false)]
        public string Marca { get; private set; } = string.Empty;

        [Write(false)]
        public string Modelo { get; private set; } = string.Empty;

        /*---------------------------------------------------------------------------------------------------------------------------------------*/

        private VeiculoEntity() { }

        public VeiculoEntity(string chassi, int anoFabricacao, string placa, int fkCliente, int fkCor, int fkModelo)
        {
            SetChassi(chassi);
            SetAnoFabricacao(anoFabricacao);
            SetPlaca(placa);
            SetFkCliente(fkCliente);
            SetFkCor(fkCor);
            SetFkModelo(fkModelo);
        }

        public override bool Atualizar(VeiculoEntity entidade)
        {
            SetChassi(entidade.Chassi);
            SetAnoFabricacao(entidade.Ano_Fabricacao);
            SetPlaca(entidade.Placa);
            SetFkCliente(entidade.Fk_Cliente);
            SetFkCor(entidade.Fk_Cor);
            SetFkModelo(entidade.Fk_Modelo);
            return Validar();
        }

        public void SetChassi(string chassi)
        {
            if (string.Equals(chassi, Chassi, StringComparison.OrdinalIgnoreCase))
                return;

            Chassi = chassi?.Trim().ToUpper() ?? string.Empty;
        }

        public void SetAnoFabricacao(int anoFabricacao) => Ano_Fabricacao = anoFabricacao;

        public void SetPlaca(string placa)
        {
            // REMOVE TRAÇO E ESPAÇO: "ABC-1234" VIRA "ABC1234"
            Placa = new string((placa ?? string.Empty)
                .Where(char.IsAsciiLetterOrDigit)
                .ToArray())
                .ToUpperInvariant();
        }

        public void SetFkCliente(int fkCliente) => Fk_Cliente = fkCliente;

        public void SetFkCor(int fkCor) => Fk_Cor = fkCor;

        public void SetFkModelo(int fkModelo) => Fk_Modelo = fkModelo;

        public void Ativar() => Ativo = true;

        public void Desativar() => Ativo = false;

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract()
                .Requires()
                .IsNotNullOrWhiteSpace(Chassi, "Chassi", "CHASSI NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Ano_Fabricacao, 1900, "Ano de Fabricação", "ANO DE FABRICAÇÃO INVÁLIDO")
                .IsTrue(Ano_Fabricacao <= DateTime.Now.Year + 1, "Ano de Fabricação", "ANO DE FABRICAÇÃO NÃO PODE ESTAR NO FUTURO")
                .IsNotNullOrWhiteSpace(Placa, "Placa", "PLACA NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Fk_Cliente, 0, "Cliente", "CLIENTE NÃO DECLARADO")
                .IsGreaterThan(Fk_Cor, 0, "Cor", "COR DO CARRO NÃO DECLARADA")
                .IsGreaterThan(Fk_Modelo, 0, "Modelo", "MODELO DO CARRO NÃO DECLARADO")
            );

            return IsValid;
        }
    }
}
