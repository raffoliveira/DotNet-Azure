using Azure.Data.Tables;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using TrilhaNetAzureDesafio.Context;
using TrilhaNetAzureDesafio.Models;

namespace TrilhaNetAzureDesafio.Controllers;

[ApiController]
[Route("[controller]")]
public class FuncionarioController : ControllerBase
{
    private readonly RHContext _context;
    private readonly string _connectionString;
    private readonly string _tableName;

    public FuncionarioController(RHContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetValue<string>("ConnectionStrings:SAConnectionString");
        _tableName = configuration.GetValue<string>("ConnectionStrings:AzureTableName");
    }

    private TableClient GetTableClient()
    {
        if (string.IsNullOrWhiteSpace(_connectionString))
            throw new InvalidOperationException("Configure ConnectionStrings:SAConnectionString para habilitar o registro de logs.");

        if (string.IsNullOrWhiteSpace(_tableName))
            throw new InvalidOperationException("Configure ConnectionStrings:AzureTableName para habilitar o registro de logs.");

        var serviceClient = new TableServiceClient(_connectionString);
        var tableClient = serviceClient.GetTableClient(_tableName);

        tableClient.CreateIfNotExists();
        return tableClient;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var funcionario = await _context.Funcionarios.FindAsync(id);

        if (funcionario == null)
            return NotFound();

        return Ok(funcionario);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(Funcionario funcionario)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Funcionarios.Add(funcionario);
        await _context.SaveChangesAsync();

        await RegistrarLogAsync(funcionario, TipoAcao.Inclusao);
        await transaction.CommitAsync();

        return CreatedAtAction(nameof(ObterPorId), new { id = funcionario.Id }, funcionario);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, Funcionario funcionario)
    {
        var funcionarioBanco = await _context.Funcionarios.FindAsync(id);

        if (funcionarioBanco == null)
            return NotFound();

        funcionarioBanco.Nome = funcionario.Nome;
        funcionarioBanco.Endereco = funcionario.Endereco;
        funcionarioBanco.Ramal = funcionario.Ramal;
        funcionarioBanco.EmailProfissional = funcionario.EmailProfissional;
        funcionarioBanco.Departamento = funcionario.Departamento;
        funcionarioBanco.Salario = funcionario.Salario;
        funcionarioBanco.DataAdmissao = funcionario.DataAdmissao;

        await using var transaction = await _context.Database.BeginTransactionAsync();
        await _context.SaveChangesAsync();
        await RegistrarLogAsync(funcionarioBanco, TipoAcao.Atualizacao);
        await transaction.CommitAsync();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Deletar(int id)
    {
        var funcionarioBanco = await _context.Funcionarios.FindAsync(id);

        if (funcionarioBanco == null)
            return NotFound();

        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.Funcionarios.Remove(funcionarioBanco);
        await _context.SaveChangesAsync();

        await RegistrarLogAsync(funcionarioBanco, TipoAcao.Remocao);
        await transaction.CommitAsync();

        return NoContent();
    }

    private async Task RegistrarLogAsync(Funcionario funcionario, TipoAcao tipoAcao)
    {
        var tableClient = GetTableClient();
        var funcionarioLog = new FuncionarioLog(
            funcionario,
            tipoAcao,
            funcionario.Id.ToString(),
            Guid.NewGuid().ToString());

        var entidade = new TableEntity(funcionarioLog.PartitionKey, funcionarioLog.RowKey)
        {
            [nameof(Funcionario.Id)] = funcionarioLog.Id,
            [nameof(Funcionario.Nome)] = funcionarioLog.Nome,
            [nameof(Funcionario.Endereco)] = funcionarioLog.Endereco,
            [nameof(Funcionario.Ramal)] = funcionarioLog.Ramal,
            [nameof(Funcionario.EmailProfissional)] = funcionarioLog.EmailProfissional,
            [nameof(Funcionario.Departamento)] = funcionarioLog.Departamento,
            [nameof(Funcionario.Salario)] = funcionarioLog.Salario,
            [nameof(Funcionario.DataAdmissao)] = funcionarioLog.DataAdmissao,
            [nameof(FuncionarioLog.TipoAcao)] = (int)funcionarioLog.TipoAcao,
            [nameof(FuncionarioLog.JSON)] = funcionarioLog.JSON
        };

        await tableClient.UpsertEntityAsync(entidade);
    }
}
