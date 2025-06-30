using AutoMapper;
using System.Text.Json;
using wm_be.Databases.Models;
using wm_be.DTOs.InboundOrder;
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
    }
}
