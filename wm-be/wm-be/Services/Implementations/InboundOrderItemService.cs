using AutoMapper;
using ExcelDataReader;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Text.Json;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
using wm_be.DTOs.Product;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class InboundOrderItemService : IInboundOrderItemService
    {
        private readonly IInboundOrderItemRepository _repo;
        private readonly IMapper _mapper;
        public InboundOrderItemService(IInboundOrderItemRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<InboundOrderItem> CreateAsync(CreateInboundOrderItemDto dto)
        {
            return await _repo.CreateAsync(dto);
        }

        public async Task<bool> CreateFileAsync(CreateInboundOrderWithFileDto dto, Guid inboundOrderId)
        {
            var items = await ReadExcelAsync(dto.FileItem);
            if (items.Count == 0)
                return false;
            return await _repo.CreateFileAsync(items, inboundOrderId);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<List<InboundOrderItemDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync().ToListAsync();
            foreach (var item in items)
            {
                if (!string.IsNullOrEmpty(item.ProductInfoJson))
                {
                    try
                    {
                        item.ProductJsonDeSerialize = JsonSerializer.Deserialize<ProductDto>(item.ProductInfoJson);
                    }
                    catch
                    {
                        item.ProductJsonDeSerialize = null;
                    }
                }
            }
            return _mapper.Map<List<InboundOrderItemDto>>(items);
        }
        public async Task<InboundOrderItemDto> GetByIdAsync(Guid id)
        {
            var item = await _repo.GetByIdAsync(id);

            if (item != null && !string.IsNullOrEmpty(item.ProductInfoJson))
            {
                try
                {
                    item.ProductJsonDeSerialize = JsonSerializer.Deserialize<ProductDto>(item.ProductInfoJson);
                }
                catch
                {
                    item.ProductJsonDeSerialize = null;
                }
            }
            return _mapper.Map<InboundOrderItemDto>(item);
        }
        public async Task<bool> UpdateAsync(UpdateInboundOrderItemDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }


        public async Task<List<CreateInboundOrderItemFromFileDto>> ReadExcelAsync(IFormFile file)
        {
            var result = new List<CreateInboundOrderItemFromFileDto>();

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
                        var item = new CreateInboundOrderItemFromFileDto();

                        // Giả sử cột tên chính xác: "ProductSerialNumber", "ZoneId", "Quantity"
                        item.ProductSerialNumber = row["ProductSerialNumber"].ToString().Trim();

                        if (Guid.TryParse(row["ZoneId"].ToString(), out var zoneId))
                            item.ZoneId = zoneId;
                        else
                            throw new Exception($"ZoneId không hợp lệ ở dòng: {row["ZoneId"]}");

                        if (int.TryParse(row["Quantity"].ToString(), out var qty))
                            item.Quantity = qty;
                        else
                            throw new Exception($"Quantity không hợp lệ ở dòng: {row["Quantity"]}");

                        result.Add(item);
                    }
                }
            }

            return result;
        }
    }
}
