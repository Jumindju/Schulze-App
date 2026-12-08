using System;
using System.Data;

namespace Infrastructure.Abstraction;

public interface IDbConnectionProvider
{
    IDbConnection DatabaseConnection { get; }
}
