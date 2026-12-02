using Finance.Domain.Entities;

namespace Finance.Application.Transactions;

public interface ITransactionRepository
{
    void Add(Transaction transaction);
}
//Neden yalnızca Add metodu var?
//Çünkü kayıt işleminin veritabanına gerçekten yazılması ve transaction yönetimi ayrı bir IUnitOfWork üzerinden yapılacak. Böylece sorumlulukları birbirinden ayırıyoruz.