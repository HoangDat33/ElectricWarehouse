using wm_be.Databases.Models;

namespace wm_be.Services.InternalTransferItems
{
    public interface IInternalTransferItemService
    {
        Task<IEnumerable<InternalTransferItem>> GetAllAsync();
        Task<IEnumerable<InternalTransferItem>> GetByTransferIdAsync(Guid transferId);
        Task<InternalTransferItem?> GetByIdAsync(Guid id);
        Task<InternalTransferItem> CreateAsync(InternalTransferItem item);
        Task<InternalTransferItem?> UpdateAsync(Guid id, InternalTransferItem updated);
        Task<bool> DeleteAsync(Guid id);
    }
}
