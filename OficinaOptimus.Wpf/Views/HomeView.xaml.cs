using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.Veiculos;
using System.Windows;
using System.Windows.Controls;

namespace OficinaOptimus.Wpf.Views
{
    public partial class HomeView : UserControl
    {
        // A HOME É UM RESUMO: MOSTRA SÓ AS MAIS ATRASADAS. A LISTA COMPLETA FICA NO MENU "Ordens de Serviço"
        private const int MaximoNaLista = 8;

        private readonly IClienteService clienteService;
        private readonly IVeiculoService veiculoService;
        private readonly IOrdemServicoService ordemServicoService;

        public HomeView(IClienteService clienteService, IVeiculoService veiculoService, IOrdemServicoService ordemServicoService)
        {
            InitializeComponent();
            this.clienteService = clienteService;
            this.veiculoService = veiculoService;
            this.ordemServicoService = ordemServicoService;

            // CADA VEZ QUE A HOME ABRE, BUSCA OS NÚMEROS DE NOVO
            Loaded += async (_, _) => await CarregarResumo();
        }

        private async Task CarregarResumo()
        {
            try
            {
                // A PAGINAÇÃO JÁ DEVOLVE O TOTAL DE ATIVOS, ENTÃO NÃO PRECISAMOS DE UM MÉTODO NOVO SÓ PARA CONTAR
                var clientes = await clienteService.GetPaginacao(string.Empty, 1);
                var veiculos = await veiculoService.GetPaginacao(string.Empty, 1);
                var (emAndamento, concluidas) = await ordemServicoService.GetTotais();
                var atrasadas = (await ordemServicoService.GetAtrasadas()).ToList();

                TxtTotalClientes.Text = clientes.TotalItens.ToString();
                TxtTotalVeiculos.Text = veiculos.TotalItens.ToString();
                TxtOsAndamento.Text = emAndamento.ToString();
                TxtOsConcluidas.Text = concluidas.ToString();

                GridAtrasadas.ItemsSource = atrasadas.Take(MaximoNaLista).ToList();
                GridAtrasadas.Visibility = atrasadas.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

                TxtResumoAtrasadas.Text = atrasadas.Count switch
                {
                    0 => "Nenhuma ordem atrasada. Tudo em dia!",
                    <= MaximoNaLista => $"{atrasadas.Count} ordem(ns) com a previsão vencida",
                    _ => $"{atrasadas.Count} ordens com a previsão vencida. Mostrando as {MaximoNaLista} mais atrasadas"
                };
            }
            catch (Exception)
            {
                TxtResumoAtrasadas.Text = "NÃO FOI POSSÍVEL CARREGAR O RESUMO. VERIFIQUE A CONEXÃO COM O BANCO";
            }
        }
    }
}