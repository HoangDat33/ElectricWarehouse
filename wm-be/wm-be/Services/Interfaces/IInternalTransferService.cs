using wm_be.Databases.Models;
using wm_be.DTOs.InternalTransfer;

namespace wm_be.Services.InternalTransfers
{
    public interface IInternalTransferService
    {
        Task<IQueryable<InternalTransfer>> GetAllAsync();
        Task<InternalTransfer?> GetByIdAsync(Guid id);
        Task<InternalTransfer> CreateAsync(CreateInternalTransferDto dto);
        Task<InternalTransfer?> UpdateAsync(UpdateInternalTransferDto dto);
        Task<bool> DeleteAsync(Guid id);
    }
}
