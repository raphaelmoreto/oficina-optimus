using OficinaOptimus.Application.Dtos._base;
using OficinaOptimus.Application.Dtos.OrdemServicos;
using OficinaOptimus.Application.Dtos.Servicos;
using OficinaOptimus.Application.Interfaces.Services.Clientes;
using OficinaOptimus.Application.Interfaces.Services.OrdemServicos;
using OficinaOptimus.Application.Interfaces.Services.Servicos;
using OficinaOptimus.Application.Interfaces.Services.StandardResponse;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace OficinaOptimus.Wpf.Views
{
    public partial class OrdemServicoModal : Window
    {
        private static readonly CultureInfo CulturaBrasil = new("pt-BR");

        // NO BANCO, "1" É O STATUS "Aberta"
        private const int StatusAberta = 1;

        private readonly IOrdemServicoService ordemServicoService;
        private readonly IClienteService clienteService;
        private readonly IServicoService servicoService;

        // "null" = ABRINDO UMA NOVA | COM VALOR = ALTERANDO ESTA ORDEM
        private readonly OrdemServicosOutputDto? ordem;

        // "ObservableCollection" AVISA A TABELA QUANDO UM ITEM ENTRA OU SAI. COM "List" A TELA NÃO ATUALIZARIA
        private readonly ObservableCollection<ItemOrdemServicosDto> itens = [];

        // A "OrdemServicosView" LÊ ESTA MENSAGEM DEPOIS QUE O MODAL FECHA
        public string MensagemSucesso { get; private set; } = string.Empty;

        public OrdemServicoModal(IOrdemServicoService ordemServicoService, IClienteService clienteService, IServicoService servicoService, OrdemServicosOutputDto? ordem = null)
        {
            InitializeComponent();
            this.ordemServicoService = ordemServicoService;
            this.clienteService = clienteService;
            this.servicoService = servicoService;
            this.ordem = ordem;

            GridItens.ItemsSource = itens;

            // SEMPRE QUE A LISTA MUDAR, SOMA O TOTAL DE NOVO
            itens.CollectionChanged += (_, _) =>
                TxtValorTotal.Text = $"Total: {itens.Sum(i => i.Subtotal).ToString("C2", CulturaBrasil)}";

            // ORDEM NOVA SEMPRE COMEÇA "Aberta", ENTÃO O STATUS SÓ PODE SER TROCADO NA ALTERAÇÃO
            CmbStatus.IsEnabled = ordem is not null;

            if (ordem is not null)
            {
                TxtTitulo.Text = $"Ordem de serviço nº {ordem.Id}";
                TxtProblema.Text = ordem.Problema_Relatado;
                TxtDiagnostico.Text = ordem.Diagnostico_Mecanico;
            }

            Loaded += async (_, _) => await CarregarDados();
        }

        // ===== LISTAS =====

        private async Task CarregarDados()
        {
            try
            {
                var clientes = (await clienteService.GetAll()).Select(c => new OpcaoDto(c.Id, c.Nome)).ToList();

                // SE O CLIENTE DA ORDEM ESTÁ INATIVO, ELE NÃO VEM NO "GetAll". SEM ISTO O CAMPO FICARIA VAZIO
                if (ordem is not null && clientes.All(c => c.Id != ordem.Fk_Cliente))
                    clientes.Insert(0, new OpcaoDto(ordem.Fk_Cliente, $"{ordem.ClienteNome} (INATIVO)"));

                CmbStatus.ItemsSource = (await ordemServicoService.GetStatus()).ToList();
                CmbStatus.SelectedValue = ordem?.Fk_Status ?? StatusAberta;
                CmbServico.ItemsSource = (await servicoService.GetAll()).ToList();
                CmbCliente.ItemsSource = clientes;

                if (ordem is not null)
                {
                    foreach (var item in await ordemServicoService.GetItens(ordem.Id))
                        itens.Add(item);

                    // ISTO DISPARA O "CmbCliente_SelectionChanged", QUE CARREGA OS VEÍCULOS
                    CmbCliente.SelectedValue = ordem.Fk_Cliente;
                }

                BtnSalvar.IsEnabled = true;
            }
            catch (Exception)
            {
                MostrarErro("NÃO FOI POSSÍVEL CARREGAR OS DADOS. VERIFIQUE A CONEXÃO COM O BANCO");
            }
        }

        // TROCOU O CLIENTE: TROCA TAMBÉM A LISTA DE VEÍCULOS
        private async void CmbCliente_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            CmbVeiculo.ItemsSource = null;

            if (CmbCliente.SelectedValue is not int idCliente)
                return;

            try
            {
                var veiculos = (await ordemServicoService.GetVeiculosDoCliente(idCliente)).ToList();

                // ENQUANTO BUSCAVA, O USUÁRIO ESCOLHEU OUTRO CLIENTE: IGNORA ESTA LISTA
                if (CmbCliente.SelectedValue as int? != idCliente)
                    return;

                var clienteDaOrdem = ordem is not null && ordem.Fk_Cliente == idCliente;

                // O VEÍCULO DA ORDEM FOI EXCLUÍDO OU MUDOU DE DONO: CONTINUA APARECENDO NESTA ORDEM
                if (clienteDaOrdem && veiculos.All(v => v.Id != ordem!.Fk_Veiculo))
                    veiculos.Insert(0, new OpcaoDto(ordem!.Fk_Veiculo, ordem.Veiculo));

                CmbVeiculo.ItemsSource = veiculos;

                if (clienteDaOrdem)
                    CmbVeiculo.SelectedValue = ordem!.Fk_Veiculo;
                else if (veiculos.Count == 1)
                    CmbVeiculo.SelectedIndex = 0; // SÓ TEM UM: JÁ DEIXA ESCOLHIDO
            }
            catch (Exception)
            {
                MostrarErro("NÃO FOI POSSÍVEL CARREGAR OS VEÍCULOS DO CLIENTE");
            }
        }

        // ===== SERVIÇOS DA ORDEM =====

        private void BtnAdicionar_Click(object sender, RoutedEventArgs e)
        {
            TxtErro.Visibility = Visibility.Collapsed;

            if (CmbServico.SelectedItem is not ServicosOutputDto servico)
            {
                MostrarErro("ESCOLHA UM SERVIÇO PARA ADICIONAR");
                return;
            }

            if (!int.TryParse(TxtQuantidade.Text, out var quantidade) || quantidade <= 0)
            {
                MostrarErro("QUANTIDADE INVÁLIDA. USE UM NÚMERO MAIOR QUE ZERO");
                return;
            }

            var existente = itens.FirstOrDefault(i => i.Fk_Servico == servico.Id);

            if (existente is null)
                itens.Add(new ItemOrdemServicosDto(servico.Id, servico.Nome, quantidade, servico.Preco));
            else
                // JÁ ESTÁ NA ORDEM: SÓ SOMA A QUANTIDADE. "with" CRIA UMA CÓPIA DO RECORD TROCANDO UM VALOR
                itens[itens.IndexOf(existente)] = existente with { Quantidade = existente.Quantidade + quantidade };

            CmbServico.SelectedItem = null;
            TxtQuantidade.Text = "1";
        }

        private void BtnRemover_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.DataContext is ItemOrdemServicosDto item)
                itens.Remove(item);
        }

        // ===== SALVAR =====

        private async void BtnSalvar_Click(object sender, RoutedEventArgs e)
        {
            TxtErro.Visibility = Visibility.Collapsed;

            // ESCOLHEU UM SERVIÇO E ESQUECEU DE CLICAR EM "+ Adicionar": AVISA, PARA ELE NÃO FICAR DE FORA
            if (CmbServico.SelectedItem is not null)
            {
                MostrarErro("CLIQUE EM \"+ Adicionar\" PARA INCLUIR O SERVIÇO ESCOLHIDO");
                return;
            }

            BtnSalvar.IsEnabled = false;
            BtnCancelar.IsEnabled = false;

            try
            {
                // "as int? ?? 0": SE NADA FOI ESCOLHIDO NA LISTA, VAI 0 E O "Validar()" RECUSA
                var dto = new OrdemServicosInputDto
                (
                    TxtProblema.Text,
                    TxtDiagnostico.Text,
                    CmbCliente.SelectedValue as int? ?? 0,
                    CmbVeiculo.SelectedValue as int? ?? 0,
                    CmbStatus.SelectedValue as int? ?? 0,
                    itens.ToList()
                );

                var resposta = ordem is null
                    ? await ordemServicoService.Insert(dto)
                    : await ordemServicoService.Update(ordem.Id, dto);

                // DEU ERRO: O MODAL CONTINUA ABERTO, COM TUDO O QUE FOI DIGITADO
                if (!resposta.Success)
                {
                    MostrarErro(MontarTextoErro(resposta));
                    return;
                }

                MensagemSucesso = resposta.Mensagem;
                DialogResult = true;
            }
            catch (Exception)
            {
                MostrarErro("ERRO AO SALVAR A ORDEM DE SERVIÇO. VERIFIQUE A CONEXÃO COM O BANCO");
            }
            finally
            {
                BtnSalvar.IsEnabled = true;
                BtnCancelar.IsEnabled = true;
            }
        }

        private static string MontarTextoErro(IStandardResponse resposta)
        {
            return resposta.Notificacoes.Count == 0
                ? resposta.Mensagem
                : $"{resposta.Mensagem}\n• {string.Join("\n• ", resposta.Notificacoes)}";
        }

        private void MostrarErro(string mensagem)
        {
            TxtErro.Text = mensagem;
            TxtErro.Visibility = Visibility.Visible;
        }
    }
}