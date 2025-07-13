using AutoMapper;
using ExcelDataReader;
using System.Data;
using System.Text.Json;
using wm_be.Databases.Models;
using wm_be.DTOs.OutboundOrder;
using wm_be.DTOs.Product;
using wm_be.Repositories.Interfaces;
using wm_be.Services.Interfaces;

namespace wm_be.Services.Implementations
{
    public class OutboundOrderItemService : IOutboundOrderItemService
    {
        private readonly IOutboundOrderItemRepository _repo;
        private readonly IMapper _mapper;
        public OutboundOrderItemService(IOutboundOrderItemRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<OutboundOrderItem> CreateAsync(CreateOutboundOrderItemDto dto)
        {
            return await _repo.CreateAsync(dto);
        }
        public async Task<bool> DeleteAsync(Guid id)
        {
            return await _repo.DeleteAsync(id);
        }
        public async Task<List<OutboundOrderItemDto>> GetAllAsync()
        {
            var items = await _repo.GetAllAsync();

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

            return _mapper.Map<List<OutboundOrderItemDto>>(items);
        }
        public async Task<OutboundOrderItemDto> GetByIdAsync(Guid id)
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

            return _mapper.Map<OutboundOrderItemDto>(item);
        }
        public async Task<bool> UpdateAsync(UpdateOutboundOrderItemDto dto)
        {
            return await _repo.UpdateAsync(dto);
        }
        public async Task<bool> CreateFileAsync(CreateOutboundOrderWithFileDto dto, Guid outboundOrderId)
        {
            var items = await ReadExcelAsync(dto.FileItem);
            if (items.Count == 0)
                return false;
            return await _repo.CreateFileAsync(items, outboundOrderId);
        }
        public async Task<List<CreateOutboundOrderItemFromFileDto>> ReadExcelAsync(IFormFile file)
        {
            var result = new List<CreateOutboundOrderItemFromFileDto>();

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
                        var item = new CreateOutboundOrderItemFromFileDto();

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
