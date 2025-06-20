using wm_be.Databases.Models;

namespace wm_be.Services.InternalTransfers
{
    public interface IInternalTransferService
    {
        Task<IEnumerable<InternalTransfer>> GetAllAsync();
        Task<InternalTransfer?> GetByIdAsync(Guid id);
        Task<InternalTransfer> CreateAsync(InternalTransfer transfer);
        Task<InternalTransfer?> UpdateAsync(Guid id, InternalTransfer updated);
        Task<bool> DeleteAsync(Guid id);
    }
}
