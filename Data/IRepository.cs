using System;
using System.Collections.Generic;
using System.Text;

namespace FleetGuard.Data;

public interface IRepository<T>
{
    List<T> GetAll();
    void Add(T item);
    void Delete(int id);
}