namespace Finance.Domain.Enums;

public enum TransactionStatus { Pending = 1, Completed = 2, Failed = 3 }

//Burada işlemin hangi aşamada olduğunu tutuyoruz.
//İşlem oluşturulur: Pending.
//Transfer başarıyla gerçekleşir: Completed.
//Bir hata oluşursa: Failed.