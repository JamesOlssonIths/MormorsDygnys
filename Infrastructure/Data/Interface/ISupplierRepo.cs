using Core.Entities;

namespace Infrasturcture.Interface;

public interface ISupplierRepo
{
    Task<List<Supplier>> ListAllAsync();

}
