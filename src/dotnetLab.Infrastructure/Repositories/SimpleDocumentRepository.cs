using Dapper;
using dotnetLab.Application.SimpleDocument.Ports.Out;
using dotnetLab.Domain.SampleDoc;
using dotnetLab.Persistence.Metadata.SampleDb;
using dotnetLab.Persistence.Metadata.SampleDb.Entities;
using Microsoft.EntityFrameworkCore;

namespace dotnetLab.Infrastructure.Repositories;

/// <summary>透過 Dapper 載入文件，以 EF Core 保存聚合狀態。</summary>
internal class SimpleDocumentRepository : ISimpleDocumentRepository
{
    private readonly SampleDbContext _dbContext;

    /// <summary>初始化文件儲存庫。</summary>
    public SimpleDocumentRepository(SampleDbContext dbContext)
    {
        this._dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<SimpleDocumentEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string Sql = """SELECT "SerialId", "DocumentNum", "Description" FROM "dbo"."SimpleDocument" WHERE "SerialId" = @id""";
        var command = new CommandDefinition(Sql, new { id }, cancellationToken: cancellationToken);
        var document = await this._dbContext.Database.GetDbConnection().QuerySingleOrDefaultAsync<SimpleDocument>(command);
        return document is null ? null : new SimpleDocumentEntity(document.DocumentNum, document.Description, document.SerialId);
    }

    /// <inheritdoc />
    public async Task SaveAsync(SimpleDocumentEntity aggregate, CancellationToken cancellationToken = default)
    {
        if (aggregate.Id == 0)
        {
            var document = new SimpleDocument { DocumentNum = aggregate.DocumentNum, Description = aggregate.Description };
            this._dbContext.SimpleDocuments.Add(document);
            try
            {
                await this._dbContext.SaveChangesAsync(cancellationToken);
            }
            finally
            {
                this._dbContext.Entry(document).State = EntityState.Detached;
            }

            aggregate.AssignSerialId(document.SerialId);
            return;
        }

        var affected = await this._dbContext.SimpleDocuments.Where(document => document.SerialId == aggregate.Id)
                                            .ExecuteUpdateAsync(update => update.SetProperty(document => document.Description, aggregate.Description), cancellationToken);
        if (affected == 0)
        {
            throw new KeyNotFoundException($"文件 {aggregate.Id} 已不存在。");
        }
    }
}