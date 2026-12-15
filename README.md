# DIO - Trilha .NET - Nuvem com Microsoft Azure
www.dio.me

## Desafio de projeto
Para este desafio, você precisará usar seus conhecimentos adquiridos no módulo de Nuvem com Microsoft Azure, da trilha .NET da DIO.

## Contexto
Você precisa construir um sistema de RH, onde para essa versão inicial do sistema o usuário poderá cadastrar os funcionários de uma empresa. 

Essa cadastro precisa precisa ter um CRUD, ou seja, deverá permitir obter os registros, criar, salvar e deletar esses registros. A sua aplicação também precisa armazenar logs de toda e qualquer alteração que venha a ocorrer com um funcionário.

## Premissas
A sua aplicação deverá ser do tipo Web API, Azure Functions ou MVC, fique a vontade para implementar a solução que achar mais adequado.

A sua aplicação deverá ser implantada no Microsoft Azure, utilizando o App Service para a API, SQL Database para o banco relacional e Azure Table para armazenar os logs.

A sua aplicação deverá armazenar os logs de todas as alterações que venha a acontecer com o funcionário. Os logs deverão serem armazenados em uma Azure Table.

A sua classe principal, a classe Funcionario e a FuncionarioLog, deve ser a seguinte:

![Diagrama da classe Funcionario](Imagens/diagrama_classe.png)

A classe FuncionarioLog é filha da classe Funcionario, pois o log terá as mesmas informações da Funcionario.

Não se esqueça de gerar a sua migration para atualização no banco de dados.

## Métodos esperados
É esperado que você crie o seus métodos conforme a seguir:


**Swagger**


![Métodos Swagger](Imagens/swagger.png)


**Endpoints**


| Verbo  | Endpoint                | Parâmetro | Body               |
|--------|-------------------------|-----------|--------------------|
| GET    | /Funcionario/{id}       | id        | N/A                |
| PUT    | /Funcionario/{id}       | id        | Schema Funcionario |
| DELETE | /Funcionario/{id}       | id        | N/A                |
| POST   | /Funcionario            | N/A       | Schema Funcionario |

Esse é o schema (model) de Funcionario, utilizado para passar para os métodos que exigirem:

```json
{
  "nome": "Nome funcionario",
  "endereco": "Rua 1234",
  "ramal": "1234",
  "emailProfissional": "email@email.com",
  "departamento": "TI",
  "salario": 1000,
  "dataAdmissao": "2022-06-23T02:58:36.345Z"
}
```

## Ambiente
Este é um diagrama do ambiente que deverá ser montado no Microsoft Azure, utilizando o App Service para a API, SQL Database para o banco relacional e Azure Table para armazenar os logs.

![Diagrama da classe Funcionario](Imagens/diagrama_api.png)


## Solução
O código está pela metade, e você deverá dar continuidade obedecendo as regras descritas acima, para que no final, tenhamos um programa funcional. Procure pela palavra comentada "TODO" no código, em seguida, implemente conforme as regras acima, incluindo a sua publicação na nuvem.

## Implementação desta solução

Foi mantida uma **ASP.NET Core Web API** porque o desafio pede endpoints HTTP e a hospedagem no Azure App Service. Azure Functions seria mais apropriado para funções pequenas disparadas por eventos ou filas; MVC seria indicado se a aplicação também precisasse renderizar páginas HTML. Aqui, a API é a opção mais simples para aprender e testar o CRUD.

Os endpoints são:

| Operação | Endpoint | Resultado |
|---|---|---|
| Consultar | `GET /Funcionario/{id}` | `200` com o funcionário ou `404` |
| Cadastrar | `POST /Funcionario` | `201` com o funcionário criado |
| Atualizar | `PUT /Funcionario/{id}` | `200` ou `404` |
| Excluir | `DELETE /Funcionario/{id}` | `204` ou `404` |

O SQL Database guarda os funcionários. Cada inclusão, atualização e remoção também gera uma entidade no Azure Table, incluindo uma cópia JSON do funcionário e o tipo de ação. A chave de partição é o ID do funcionário, para manter juntos os registros de auditoria mesmo se ele mudar de departamento. A gravação SQL fica em uma transação até o Azure Table confirmar o log; assim, uma falha ao gravar o log desfaz a alteração SQL. Como os serviços são independentes, ainda não existe transação distribuída: por exemplo, uma falha no commit do SQL depois de o Table aceitar o log pode deixar um log sem a alteração correspondente.

## Executar localmente

1. Instale o **SDK do .NET 10 (LTS)**. O projeto usa `net10.0` e os pacotes do Entity Framework Core usam a versão `10.0.16`.
2. Crie um banco SQL e uma conta de armazenamento com suporte a Azure Table (ou use recursos já existentes).
3. Configure as chaves `ConnectionStrings:ConexaoPadrao`, `ConnectionStrings:SAConnectionString` e `ConnectionStrings:AzureTableName` em **User Secrets** ou variáveis de ambiente. Para User Secrets, no diretório do projeto, inicialize o recurso e defina cada valor:

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:ConexaoPadrao" "<connection-string-SQL>"
   dotnet user-secrets set "ConnectionStrings:SAConnectionString" "<connection-string-Storage>"
   dotnet user-secrets set "ConnectionStrings:AzureTableName" "FuncionarioLog"
   ```

   Substitua os dois valores entre `< >` pelas connection strings reais. Não coloque senhas ou connection strings reais em `appsettings.json` nem no Git. Em variáveis de ambiente, use `ConnectionStrings__ConexaoPadrao`, `ConnectionStrings__SAConnectionString` e `ConnectionStrings__AzureTableName`.
4. Aplique a migration existente no banco:

   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.16
   dotnet ef database update
   ```

   Se você já tiver uma versão anterior do `dotnet-ef` instalada globalmente, atualize-a com `dotnet tool update --global dotnet-ef --version 10.0.16`.

5. Inicie a API e abra o Swagger:

   ```bash
   dotnet run
   ```

   Use a URL mostrada no terminal com `/swagger` no final. O Azure Table `FuncionarioLog` é criado automaticamente na primeira gravação. Exemplo do corpo para `POST /Funcionario`:

   ```json
   {
     "nome": "Ana Silva",
     "endereco": "Rua 1234",
     "ramal": "1234",
     "emailProfissional": "ana@example.com",
     "departamento": "TI",
     "salario": 1000,
     "dataAdmissao": "2022-06-23T02:58:36.345Z"
   }
   ```

## Criar os recursos no Portal Azure

Os nomes dos botões podem variar um pouco conforme o idioma e as atualizações do portal. Crie todos os recursos na mesma região e, de preferência, no mesmo grupo de recursos.

1. **Criar um grupo de recursos:** no [portal.azure.com](https://portal.azure.com), pesquise por **Grupos de recursos** > **Criar**. Escolha a assinatura, informe um nome (por exemplo, `rg-rh-dev`) e uma região. O grupo serve para organizar e remover juntos os recursos deste projeto.
2. **Criar a conta de armazenamento:** pesquise **Contas de armazenamento** > **Criar**. Selecione o grupo criado, informe um nome globalmente único em letras minúsculas, escolha desempenho **Standard**, redundância **LRS** e tipo de conta **StorageV2 (general purpose v2)**. Em **Revisar + criar**, valide e crie. Depois de implantada, abra a conta e confirme que o serviço **Tabelas (Tables)** está disponível.
3. **Copiar a connection string da conta:** na conta de armazenamento, abra **Segurança + rede** > **Chaves de acesso** e copie a **Connection string** de `key1`. Trate-a como senha: não a envie em mensagens nem a salve no repositório. Esta será a configuração `ConnectionStrings__SAConnectionString`.
4. **Criar o banco SQL:** pesquise **Bancos de dados SQL** > **Criar**. Crie um novo servidor SQL quando solicitado, anotando o nome do servidor, o login administrador e a senha em local seguro. Escolha um nível de computação econômico para desenvolvimento e crie o banco. No recurso do servidor, abra **Rede** e habilite o acesso público. Para a primeira configuração, adicione o IP do seu computador às regras de firewall se for executar a migration localmente. Para o App Service, adicione também uma regra de firewall para permitir conexões dos serviços Azure, ou configure uma opção de rede privada mais restritiva. A regra ampla de serviços Azure é mais simples para estudo, mas não é a recomendação para produção.
5. **Montar a connection string SQL:** no banco, abra **Strings de conexão** e escolha **ADO.NET**. Copie o modelo e substitua banco, usuário e senha. O valor será `ConnectionStrings__ConexaoPadrao`. Não compartilhe nem faça commit desse valor. Antes de continuar, execute localmente `dotnet ef database update` com essa string para criar a tabela `Funcionarios`.
6. **Criar o App Service:** pesquise **Aplicativo Web** > **Criar**. Selecione o grupo, dê um nome globalmente único à aplicação, escolha **Código**, o sistema operacional e o runtime **.NET 10**. Escolha um plano de App Service econômico para testes e crie. O App Service será o endereço HTTPS público da API.
7. **Configurar as variáveis da API:** abra o App Service > **Configuração** > **Configurações do aplicativo** e adicione:

   | Nome | Valor |
   |---|---|
   | `ConnectionStrings__ConexaoPadrao` | Connection string ADO.NET do SQL |
   | `ConnectionStrings__SAConnectionString` | Connection string da conta de armazenamento |
   | `ConnectionStrings__AzureTableName` | `FuncionarioLog` |

   Salve e confirme a reinicialização do aplicativo. As configurações do App Service substituem os valores locais do `appsettings.json`.
8. **Publicar a API:** no diretório do projeto, publique com `dotnet publish -c Release`. Publique a saída no App Service pelo Visual Studio, pela extensão Azure do VS Code ou pelo método de implantação configurado no próprio App Service. Não publique arquivos de configuração que contenham segredos. Confirme que a implantação terminou sem erros.
9. **Testar na nuvem:** abra `https://<nome-do-app>.azurewebsites.net/swagger`. Cadastre um funcionário pelo `POST`, consulte pelo `GET`, atualize pelo `PUT` e remova pelo `DELETE`. No portal, abra **Navegador de armazenamento** da conta > **Tabelas** e verifique a tabela `FuncionarioLog` e os registros de cada operação.

> **Runtime:** o projeto usa .NET 10 LTS (`net10.0`), Entity Framework Core 10.0.16 e Swashbuckle 10.3.1. Se o App Service não oferecer .NET 10 na região ou no sistema operacional escolhido, confirme a disponibilidade antes de criar o recurso ou publique a aplicação como contêiner Linux com o runtime .NET 10.