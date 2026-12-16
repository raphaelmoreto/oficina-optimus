using Dapper.Contrib.Extensions;
using Flunt.Notifications;
using Flunt.Validations;
using OficinaOptimus.Domain.Entities.Base;

namespace OficinaOptimus.Domain.Entities.Veiculos
{
    [Table("Veiculos")]
    public class VeiculosEntity : BaseEntity<VeiculosEntity>
    {
        public string Chassi { get; private set; } = string.Empty;

        public int Ano_Fabricacao { get; private set; }

        public string Placa { get; private set; } = string.Empty;

        public int Fk_Cliente { get; private set; }

        public int Fk_Cor {  get; private set; }

        public int Fk_Modelo { get; private set; }

        private VeiculosEntity() { }

        public VeiculosEntity(string chassi, int anoFabricacao, string placa, int fkCliente, int fkCor, int fkModelo)
        {
            SetChassi(chassi);
            SetAnoPublicacao(anoFabricacao);
            SetPlaca(placa);
            SetFkCliente(fkCliente);
            SetFkCor(fkCor);
            SetFkModelo(fkModelo);
        }

        public override bool Atualizar(VeiculosEntity entidade)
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

        public override bool Validar()
        {
            Clear();

            AddNotifications(new Contract<Notification>()
                .Requires()
                .IsNotNullOrWhiteSpace(Chassi, "Chassi", "CHASSI NÃO PODE SER NULO/VÁZIO")
                .AreNotEquals(Ano_Fabricacao, DateTime.MinValue, "Ano de Fabricação", "ANO DE FABRICAÇÃO NÃO PODE SER NULO/VÁZIO")
                .IsNotNullOrWhiteSpace(Placa, "Placa", "PLACA NÃO PODE SER NULO/VÁZIO")
                .IsGreaterThan(Fk_Cliente, 0, "Cliente", "CLIENTE NÃO DECLARADO")
                .IsGreaterThan(Fk_Cor, 0, "Cor", "COR DO CARRO NÃO DECLARADA")
                .IsGreaterThan(Fk_Modelo, 0, "Modelo", "MODELO DO CARRO NÃO DECLARADO")
            );

            return IsValid;
        }
    }
}
