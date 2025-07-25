using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.InternalTransfer;

namespace wm_be.Services.InternalTransferItems
{
    public interface IInternalTransferItemService
    {
        Task<IEnumerable<InternalTransferItem>> GetAllAsync();
        Task<IEnumerable<InternalTransferItem>> GetByTransferIdAsync(Guid transferId);
        Task<InternalTransferItem?> GetByIdAsync(Guid id);
        Task<InternalTransferItem> CreateAsync(CreateInternalTransferItemDto dto);
        Task<bool> CreateFileAsync(CreateInternalTransferItemWithFileDto dto, Guid interalTransferId);
        Task<InternalTransferItem?> UpdateAsync(UpdateInternalTransferItemDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
