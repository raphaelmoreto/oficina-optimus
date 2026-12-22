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

        private VeiculoEntity() { }

        public VeiculoEntity(string chassi, int anoFabricacao, string placa, int fkCliente, int fkCor, int fkModelo)
        {
            SetChassi(chassi);
            SetAnoPublicacao(anoFabricacao);
            SetPlaca(placa);
            SetFkCliente(fkCliente);
            SetFkCor(fkCor);
            SetFkModelo(fkModelo);
        }

        public override bool Atualizar(VeiculoEntity entidade)
        {
            SetChassi(entidade.Chassi);
            SetAnoPublicacao(entidade.Ano_Fabricacao);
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

            Chassi = chassi.Trim().ToUpper() ?? string.Empty;
        }

        public void SetAnoPublicacao(int anoFabricacao)
        {
            if (anoFabricacao <= 0 || anoFabricacao == Ano_Fabricacao)
                return;

            Ano_Fabricacao = anoFabricacao;
        }

        public void SetPlaca(string placa)
        {
            if (string.Equals(placa, Placa, StringComparison.OrdinalIgnoreCase))
                return;

            Placa = placa.Trim().ToUpper() ?? string.Empty;
        }

        public void SetFkCliente(int fkCliente)
        {
            if (fkCliente <= 0 || fkCliente == Fk_Cliente)
                return;

            Fk_Cliente = fkCliente;
        }

        public void SetFkCor(int fkCor)
        {
            if (fkCor <= 0 || fkCor == Fk_Cor)
                return;

            Fk_Cor = fkCor;
        }

        public void SetFkModelo(int fkModelo)
        {
            if (fkModelo <= 0 || fkModelo == Fk_Modelo)
                return;

            Fk_Modelo = fkModelo;
        }

        public void Ativar() => Ativo = true;

        public void Desativar() => Ativo = false;

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract()
                .Requires()
                .IsNotNullOrWhiteSpace(Chassi, "Chassi", "CHASSI NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Ano_Fabricacao, 1900, "Ano de Fabricação", "ANO DE FABRICAÇÃO INVÁLIDO")
                .IsNotNullOrWhiteSpace(Placa, "Placa", "PLACA NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Fk_Cliente, 0, "Cliente", "CLIENTE NÃO DECLARADO")
                .IsGreaterThan(Fk_Cor, 0, "Cor", "COR DO CARRO NÃO DECLARADA")
                .IsGreaterThan(Fk_Modelo, 0, "Modelo", "MODELO DO CARRO NÃO DECLARADO")
            );

            return IsValid;
        }
    }
}
