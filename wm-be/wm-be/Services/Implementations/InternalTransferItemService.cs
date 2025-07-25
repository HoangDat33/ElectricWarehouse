using System;
using ExcelDataReader;
using System.Data;
using Microsoft.EntityFrameworkCore;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.InternalTransfer;
using wm_be.Repositories.Interfaces;
using static wm_be.Databases.Models.Enums;

namespace wm_be.Services.InternalTransferItems
{
    public class InternalTransferItemService : IInternalTransferItemService
    {
        private readonly IInternalTransferItemRepository _repo;

        public InternalTransferItemService(IInternalTransferItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<InternalTransferItem>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<IEnumerable<InternalTransferItem>> GetByTransferIdAsync(Guid transferId)
        {
            return await _repo.GetByTransferIdAsync(transferId);
        }

        public async Task<InternalTransferItem?> GetByIdAsync(Guid id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<InternalTransferItem> CreateAsync(CreateInternalTransferItemDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<InternalTransferItem?> UpdateAsync(UpdateInternalTransferItemDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }

        public async Task<bool> CreateFileAsync(CreateInternalTransferItemWithFileDto dto, Guid interalTransferId)
        {
            var items = await ReadExcelAsync(dto.FileItem);
            if (items.Count == 0)
                return false;
            return await _repo.CreateFileAsync(items, interalTransferId);
        }

        public async Task<List<CreateInternalTransferItemFromFileDto>> ReadExcelAsync(IFormFile file)
        {
            var result = new List<CreateInternalTransferItemFromFileDto>();

            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);
                stream.Position = 0;

                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var conf = new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    };

                    var dataSet = reader.AsDataSet(conf);
                    var table = dataSet.Tables[0];

                    foreach (DataRow row in table.Rows)
                    {
                        var item = new CreateInternalTransferItemFromFileDto();

                        item.ProductSerialNumber = row["ProductSerialNumber"]?.ToString()?.Trim();

                        if (Guid.TryParse(row["FormZoneID"]?.ToString(), out var formZoneId))
                            item.FormZoneID = formZoneId;
                        else
                            throw new Exception($"FormZoneID không hợp lệ: {row["FormZoneID"]}");

                        if (Guid.TryParse(row["ToZoneID"]?.ToString(), out var toZoneId))
                            item.ToZoneID = toZoneId;
                        else
                            throw new Exception($"ToZoneID không hợp lệ: {row["ToZoneID"]}");

                        item.ItemNote = row["ItemNote"]?.ToString()?.Trim();

                        if (Enum.TryParse<TransferStatus>(row["Status"]?.ToString(), out var status))
                            item.Status = status;
                        else
                            throw new Exception($"Status không hợp lệ: {row["Status"]}");

                        if (int.TryParse(row["Quantity"]?.ToString(), out var qty))
                            item.Quantity = qty;
                        else
                            throw new Exception($"Quantity không hợp lệ: {row["Quantity"]}");

                        result.Add(item);
                    }
                }
            }
            return result;
        }

    }

}
