using Finance.Application.Transactions;
using Finance.Domain.Entities;

namespace Finance.Infrastructure.Persistence.Repositories;

public class TransactionRepository(FinanceDbContext db) : ITransactionRepository
{
    public void Add(Transaction transaction)
    {
        db.Transactions.Add(transaction);
    }
}

