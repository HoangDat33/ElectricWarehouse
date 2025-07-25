using wm_be.Databases.Models;

namespace wm_be.Repositories.Interfaces
{
    public interface IInternalTransferRepository
    {
        Task<IEnumerable<InternalTransfer>> GetAllAsync();
        Task<InternalTransfer?> GetByIdAsync(Guid id);
        Task<InternalTransfer> CreateAsync(InternalTransfer transfer);
        Task<InternalTransfer?> UpdateAsync(Guid id, InternalTransfer updated);
        Task<bool> DeleteAsync(Guid id);
    }
}
