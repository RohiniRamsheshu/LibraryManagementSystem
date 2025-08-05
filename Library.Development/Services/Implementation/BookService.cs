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
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Task<IEnumerable<Book>> GetAvailableBooksAsync()
        {
            return _bookRepository.GetAvailableBooksAsync();
        }

        public Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            return _bookRepository.GetAllBooksAsync();
        }
    }

}
