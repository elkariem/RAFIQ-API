using Microsoft.EntityFrameworkCore.Storage;
using RAFIQ.Application.Persistence;
using RAFIQ.Domain.Entities;
using RAFIQ.Infrastructure.Persistence.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RAFIQ.Infrastructure.Persistence
{
    public class RafiqContextUnitOfWork : IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = new Dictionary<string, object>();

        private readonly RafiqContext _context;

        private IDbContextTransaction? _transaction;

        public RafiqContextUnitOfWork(RafiqContext context)
        {
            _context = context;
        }

        public IGenericRepository<T> Repository<T>() where T : BaseEntity
        {
            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
                _repositories.Add(type, new GenericRepository<T>(_context));

            return (IGenericRepository<T>)_repositories[type];
        }

        public async Task<int> CompleteAsync()
            => await _context.SaveChangesAsync();

        public async Task BeginTransactionAsync()
        {
            if (_transaction is not null)
                throw new InvalidOperationException("A transaction is already active.");

            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if (_transaction is null)
                throw new InvalidOperationException("No active transaction.");

            try
            {
                await _transaction.CommitAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync()
        {
            if (_transaction is null)
                return;

            try
            {
                await _transaction.RollbackAsync();
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}
