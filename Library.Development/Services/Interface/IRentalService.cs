using Library.Development.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Development.Services.Interface
{
    public interface IRentalService
    {
        Task<bool> RentBookAsync(int bookId, int memberId);
        Task<string> ReturnBookAsync(int bookId, int memberId);
        Task<IEnumerable<BookRental>> GetRentalHistoryAsync(int memberId);
    }

}
