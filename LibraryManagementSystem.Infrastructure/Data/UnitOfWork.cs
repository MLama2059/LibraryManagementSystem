using LibraryManagementSystem.Domain.Interfaces;
using LibraryManagementSystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LibraryManagementSystem.Infrastructure.Data
{
    public class UnitOfWork(ApplicationDbContext _context) : IUnitOfWork
    {
        private IBookRepository? _books;
        private ILoanRepository? _loans;
        private IDbContextTransaction? _transaction;

        public IBookRepository Books => _books ??= new BookRepository(_context);

        public ILoanRepository Loans => _loans ??= new LoanRepository(_context);

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            if (_transaction is null) return;
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        public async Task RollbackAsync()
        {
            if (_transaction is null) return;
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}
