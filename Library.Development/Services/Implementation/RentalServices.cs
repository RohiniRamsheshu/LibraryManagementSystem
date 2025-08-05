using Library.Development.Models;
using Library.Development.Repositories.Interface;
using Library.Development.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Development.Services.Implementation
{
    public class RentalService : IRentalService
    {
        private readonly IRentalRepository _rentalRepository;

        public RentalService(IRentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }

        public Task<bool> RentBookAsync(int bookId, int memberId)
        {
            return _rentalRepository.RentBookAsync(bookId, memberId);
        }

        public Task<string> ReturnBookAsync(int bookId, int memberId)
        {
            return _rentalRepository.ReturnBookAsync(bookId, memberId);
        }

        

        public async Task<IEnumerable<BookRental>> GetRentalHistoryAsync(int memberId)
        {
            return await _rentalRepository.GetRentalHistoryAsync(memberId);
        }

    }

}
