using HomeGuard.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace HomeGuard.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<T> Repository<T>() where T : class;

    Task<int> SaveChangesAsync();
}