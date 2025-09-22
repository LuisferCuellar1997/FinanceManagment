using Application.DTOs;
using Application.Repositories;
using Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class TransactionService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITransactionRepository _transactionRepository;

        public TransactionService(IUserRepository userRepository, ICategoryRepository categoryRepository, ITransactionRepository transactionRepository)
        {
            _userRepository = userRepository;
            _categoryRepository = categoryRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<IEnumerable<TransactionDTO>> GetAllTransactions()
        {
            var transactions=await _transactionRepository.GetAllTransactions();
            var users=await _userRepository.GetAllUsers();
            var categories=await _categoryRepository.GetAllCategories();
            return (
                from t in transactions
                join u in users on t.UserId equals u.Id
                join c in categories on t.CategoryId equals c.Id
                select new TransactionDTO(t.Id,t.Amount,t.Date, c.Name, u.Email, t.Note,t.PaymentMethod)
                );
        }

        public async Task<TransactionDTO> CreateTransaction(TransactionDTO transactionDTO)
        {
            if(transactionDTO.CategoryName == null)throw new ArgumentNullException(nameof(transactionDTO.CategoryName));
            var categories = await _categoryRepository.GetCategoryByName(transactionDTO.CategoryName);
            if (transactionDTO.UserEmail == null) throw new ArgumentNullException(nameof(transactionDTO.UserEmail));
            var user =await _userRepository.GetUserByEmail(transactionDTO.UserEmail);
            var result = await _transactionRepository
                .CreateTransaction(
                new TransactionDomain
                (
                 transactionDTO.Id,
                 user.Id,
                 categories.Id,
                 transactionDTO.Amount,
                 transactionDTO.Date,
                 transactionDTO.Note,
                 transactionDTO.PaymentMethod
                 ));
            return transactionDTO;
        }
    }
}
