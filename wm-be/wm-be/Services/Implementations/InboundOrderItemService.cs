using AutoMapper;
using Microsoft.EntityFrameworkCore;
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

        public async Task<bool> CreateFileAsync(List<CreateInboundOrderItemFromFileDto> dto, Guid inboundOrderId)
        {
            return await _repo.CreateFileAsync(dto, inboundOrderId);
        }

        public Task<InboundOrderItem> CreateFileAsync(CreateInboundOrderItemDto dto)
        {
            throw new NotImplementedException();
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
    }
}
