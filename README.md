# 🔧 Oficina Optimus - Sistema de Gestão

## 📖 Sobre o Projeto

O **Oficina Optimus** é um sistema desktop desenvolvido para gerenciar uma oficina de automóveis:

* 👥 Clientes
* 🚗 Veículos
* 🛠️ Serviços prestados
* 📋 Ordens de serviço

O objetivo é auxiliar oficinas na organização de seus processos, facilitando o cadastro de clientes e veículos, a abertura de ordens de serviço e o acompanhamento dos atendimentos, do diagnóstico até a conclusão.

---

## 🏗️ Arquitetura

O projeto segue uma arquitetura em camadas, promovendo separação de responsabilidades e facilidade de manutenção:

```
OficinaOptimus
│
├── OficinaOptimus.Wpf            → Camada de apresentação (telas, modais e estilos)
├── OficinaOptimus.Application    → Serviços, DTOs e mapeamentos
├── OficinaOptimus.Domain         → Entidades, validações e interfaces dos repositórios
├── OficinaOptimus.Infrastructure → Acesso a dados e script do banco
└── OficinaOptimus.IoC            → Injeção de dependência
```

---

## ⚙️ Tecnologias Utilizadas

* **.NET 9**
* **WPF** (interface desktop para Windows)
* **SQL Server**
* **Dapper** (ORM leve)
* **Dapper.Contrib** (Insert, Update e busca por Id sem escrever SQL)
* **Microsoft.Data.SqlClient** (conexão com o SQL Server)
* **BCrypt.Net-Next** (hash das senhas)
* **Microsoft.Extensions.Hosting** (configuração e injeção de dependência na aplicação desktop)

---

## 📦 Dependências por Projeto

### 🔹 OficinaOptimus.Wpf

* Microsoft.Extensions.Hosting
* Microsoft.Extensions.DependencyInjection
* Referência para Application e IoC

### 🔹 OficinaOptimus.Application

* BCrypt.Net-Next
* Referência para Domain

### 🔹 OficinaOptimus.Domain

* Entidades
* Regras de negócio
* Interfaces
* Validações próprias (`Notifiable` e `Contract`)
* Dapper.Contrib

### 🔹 OficinaOptimus.Infrastructure

* Microsoft.Data.SqlClient
* Microsoft.Extensions.Configuration
* Referência para Application e Domain

### 🔹 OficinaOptimus.IoC

* Configuração de Injeção de Dependência
* Microsoft.Extensions.Configuration
* Microsoft.Extensions.DependencyInjection
* Referência para Application, Domain e Infrastructure

---

## 🔐 Autenticação

O acesso ao sistema é feito por **usuário e senha**. As senhas são guardadas no banco como hash **BCrypt**, nunca em texto puro.

Fluxo básico:

1. Usuário informa login e senha
2. O sistema compara a senha digitada com o hash do banco
3. Se estiver correta e o usuário estiver ativo, a tela principal é aberta

---

## 🚀 Como Executar o Projeto

### Pré-requisitos

* Windows
* .NET 9 SDK
* SQL Server (a edição Express é suficiente)
* Visual Studio 2022 ou VS Code

### 1. Clone o repositório

```bash
git clone https://github.com/raphaelmoreto/oficina-optimus.git
cd oficina-optimus
```

### 2. Crie o banco de dados

O script está em `OficinaOptimus.Infrastructure/SqlScript/banco.txt`. No SQL Server Management Studio:

1. Execute primeiro só a linha `CREATE DATABASE OficinaOptimus;`
2. Depois execute o restante do script, a partir de `USE OficinaOptimus;`

O script cria as tabelas e já insere dados de exemplo, incluindo o usuário `admin`.

### 3. Configure a conexão

Em `OficinaOptimus.Wpf/appsettings.json`, troque o `Data Source` pelo nome do seu servidor:

```json
{
  "ConnectionStrings": {
    "OficinaOptimus": "Data Source=SEU_SERVIDOR\\SQLEXPRESS;Initial Catalog=OficinaOptimus;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

### 4. Execute a aplicação

```bash
cd OficinaOptimus.Wpf
dotnet run
```

> Execute de dentro da pasta `OficinaOptimus.Wpf`, pois é nela que o programa procura o `appsettings.json`.

No Visual Studio, defina o `OficinaOptimus.Wpf` como projeto de inicialização e pressione `F5`.

---

## 📊 Funcionalidades

* Login de usuários
* Tela inicial com resumo da oficina e ordens de serviço atrasadas
* Cadastro de clientes
* Cadastro de veículos, vinculados ao cliente
* Cadastro de serviços e preços
* Ordens de serviço com problema relatado, diagnóstico, status e serviços realizados
* Cálculo automático do valor total da ordem
* Pesquisa e paginação em todas as listagens
* Exclusão lógica (o registro fica inativo, sem ser apagado do banco)

### Status da ordem de serviço

| Status | Observação |
| --- | --- |
| Aberta | Toda ordem nova começa aqui |
| Aguardando Diagnóstico | |
| Em Diagnóstico | |
| Aguardando Aprovação | |
| Aguardando Peças | |
| Em Execução | |
| Concluída | Exige pelo menos um serviço na ordem |
| Cancelada | A ordem fica inativa e sai da listagem |

---

## 🧠 Boas Práticas Aplicadas

* Separação por camadas
* Injeção de dependência
* Uso de interfaces
* Validações dentro das entidades
* Consultas SQL com parâmetros (proteção contra SQL Injection)
* Transação ao gravar a ordem de serviço e seus itens
* Senhas com hash
* Código desacoplado (tentei KK)

---

## 📌 Melhorias Futuras

* Cadastro de usuários pela aplicação
* Controle de permissões
* Registrar a data de conclusão das ordens e exibir o faturamento do mês
* Impressão da ordem de serviço em PDF
* Adicionar logs estruturados
* Criar testes automatizados

---

## 👨‍💻 Autor

Desenvolvido por **Raphael** + **Claude**

---
