'use client';

import React from 'react';
import { Search, X, Filter, SlidersHorizontal } from 'lucide-react';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select';
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from '@/components/ui/popover';
import { Badge } from '@/components/ui/badge';
import { Separator } from '@/components/ui/separator';
import { Label } from '@/components/ui/label';

interface FilterState {
  globalFilter: string;
  statusFilter: string;
  capacityFilter: string;
  occupancyFilter: string;
}

interface SearchFilterBarProps {
  filters: FilterState;
  onFiltersChange: (filters: FilterState) => void;
  onClearFilters: () => void;
  totalItems: number;
  filteredItems: number;
}

export function SearchFilterBar({
  filters,
  onFiltersChange,
  onClearFilters,
  totalItems,
  filteredItems,
}: SearchFilterBarProps) {
  const { globalFilter, statusFilter, capacityFilter, occupancyFilter } = filters;

  const updateFilter = (key: keyof FilterState, value: string) => {
    onFiltersChange({ ...filters, [key]: value });
  };

  const hasFilters = 
    globalFilter || 
    statusFilter !== 'all' || 
    capacityFilter !== 'all' || 
    occupancyFilter !== 'all';

  const activeFiltersCount = [
    statusFilter !== 'all',
    capacityFilter !== 'all', 
    occupancyFilter !== 'all'
  ].filter(Boolean).length;

  return (
    <Card>
      <CardHeader className="pb-4">
        <div className="flex items-center justify-between">
          <CardTitle className="flex items-center gap-2">
            <Search className="h-5 w-5" />
            Tìm kiếm & Bộ lọc
          </CardTitle>
          <div className="text-sm text-muted-foreground">
            Hiển thị {filteredItems} / {totalItems} kết quả
          </div>
        </div>
      </CardHeader>
      <CardContent className="space-y-4">
        {/* Search Row */}
        <div className="flex flex-col lg:flex-row gap-4">
          {/* Main Search */}
          <div className="flex-1">
            <div className="relative">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 h-4 w-4 text-muted-foreground" />
              <Input
                placeholder="Tìm kiếm theo tên khu vực, mô tả..."
                value={globalFilter}
                onChange={(e) => updateFilter('globalFilter', e.target.value)}
                className="pl-10 h-10"
              />
              {globalFilter && (
                <Button
                  variant="ghost"
                  size="sm"
                  className="absolute right-1 top-1/2 -translate-y-1/2 h-8 w-8 p-0"
                  onClick={() => updateFilter('globalFilter', '')}
                >
                  <X className="h-4 w-4" />
                </Button>
              )}
            </div>
          </div>

          {/* Quick Status Filter */}
          <div className="w-full lg:w-[200px]">
            <Select value={statusFilter} onValueChange={(value) => updateFilter('statusFilter', value)}>
              <SelectTrigger className="h-10">
                <SelectValue placeholder="Trạng thái" />
              </SelectTrigger>                <SelectContent>
                  <SelectItem value="all">Tất cả trạng thái</SelectItem>
                  <SelectItem value="active">
                    <div className="flex items-center gap-2">
                      <div className="w-2 h-2 bg-green-500 rounded-full"></div>
                      Có sẵn
                    </div>
                  </SelectItem>
                  <SelectItem value="inactive">
                    <div className="flex items-center gap-2">
                      <div className="w-2 h-2 bg-red-500 rounded-full"></div>
                      Không có sẵn
                    </div>
                  </SelectItem>
                </SelectContent>
            </Select>
          </div>

          {/* Advanced Filters */}
          <Popover>
            <PopoverTrigger asChild>
              <Button variant="outline" className="h-10">
                <SlidersHorizontal className="mr-2 h-4 w-4" />
                Bộ lọc nâng cao
                {activeFiltersCount > 0 && (
                  <Badge variant="secondary" className="ml-2 h-5 w-5 p-0 flex items-center justify-center text-xs">
                    {activeFiltersCount}
                  </Badge>
                )}
              </Button>
            </PopoverTrigger>
            <PopoverContent className="w-80" align="end">
              <div className="space-y-4">
                <div>
                  <h4 className="font-medium mb-3">Bộ lọc nâng cao</h4>
                </div>

                <Separator />

                {/* Capacity Filter */}
                <div className="space-y-2">
                  <Label htmlFor="capacity-filter">Sức chứa</Label>
                  <Select 
                    value={capacityFilter} 
                    onValueChange={(value) => updateFilter('capacityFilter', value)}
                  >
                    <SelectTrigger id="capacity-filter">
                      <SelectValue placeholder="Chọn khoảng sức chứa" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="all">Tất cả</SelectItem>
                      <SelectItem value="small">Nhỏ (&lt; 100)</SelectItem>
                      <SelectItem value="medium">Trung bình (100-500)</SelectItem>
                      <SelectItem value="large">Lớn (500-1000)</SelectItem>
                      <SelectItem value="xlarge">Rất lớn (&gt; 1000)</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Occupancy Filter */}
                <div className="space-y-2">
                  <Label htmlFor="occupancy-filter">Tỷ lệ sử dụng</Label>
                  <Select 
                    value={occupancyFilter} 
                    onValueChange={(value) => updateFilter('occupancyFilter', value)}
                  >
                    <SelectTrigger id="occupancy-filter">
                      <SelectValue placeholder="Chọn tỷ lệ sử dụng" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="all">Tất cả</SelectItem>
                      <SelectItem value="empty">Trống (0%)</SelectItem>
                      <SelectItem value="low">Thấp (1-30%)</SelectItem>
                      <SelectItem value="medium">Trung bình (31-70%)</SelectItem>
                      <SelectItem value="high">Cao (71-90%)</SelectItem>
                      <SelectItem value="full">Gần đầy (&gt;90%)</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                <Separator />

                <div className="flex justify-end">
                  <Button variant="outline" size="sm" onClick={onClearFilters}>
                    <X className="mr-2 h-4 w-4" />
                    Xóa tất cả
                  </Button>
                </div>
              </div>
            </PopoverContent>
          </Popover>

          {/* Clear All Button */}
          {hasFilters && (
            <Button variant="ghost" onClick={onClearFilters} className="h-10">
              <X className="mr-2 h-4 w-4" />
              Xóa bộ lọc
            </Button>
          )}
        </div>

        {/* Active Filters Display */}
        {hasFilters && (
          <div className="flex flex-wrap gap-2">
            {globalFilter && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Tìm kiếm: "{globalFilter}"
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('globalFilter', '')}
                />
              </Badge>
            )}
            {statusFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Trạng thái: {statusFilter === 'active' ? 'Có sẵn' : 'Không có sẵn'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('statusFilter', 'all')}
                />
              </Badge>
            )}
            {capacityFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Sức chứa: {capacityFilter === 'small' ? 'Nhỏ' : 
                          capacityFilter === 'medium' ? 'Trung bình' : 
                          capacityFilter === 'large' ? 'Lớn' : 'Rất lớn'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('capacityFilter', 'all')}
                />
              </Badge>
            )}
            {occupancyFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Tỷ lệ: {occupancyFilter === 'empty' ? 'Trống' : 
                       occupancyFilter === 'low' ? 'Thấp' : 
                       occupancyFilter === 'medium' ? 'Trung bình' : 
                       occupancyFilter === 'high' ? 'Cao' : 'Gần đầy'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('occupancyFilter', 'all')}
                />
              </Badge>
            )}
          </div>
        )}
      </CardContent>
    </Card>
  );
}

// Hook để quản lý filters
export function useSearchFilters() {
  const [filters, setFilters] = React.useState<FilterState>({
    globalFilter: '',
    statusFilter: 'all',
    capacityFilter: 'all',
    occupancyFilter: 'all',
  });

  const clearFilters = () => {
    setFilters({
      globalFilter: '',
      statusFilter: 'all',
      capacityFilter: 'all',
      occupancyFilter: 'all',
    });
  };

  const applyFilters = (data: any[]) => {
    return data.filter((item) => {
      // Global search
      if (filters.globalFilter) {
        const searchTerm = filters.globalFilter.toLowerCase();
        const matchesSearch = 
          item.name?.toLowerCase().includes(searchTerm) ||
          item.description?.toLowerCase().includes(searchTerm);
        if (!matchesSearch) return false;
      }

      // Status filter
      if (filters.statusFilter !== 'all') {
        const statusValue = filters.statusFilter === 'active' ? 0 : 1;
        if (item.status !== statusValue) return false;
      }

      // Capacity filter
      if (filters.capacityFilter !== 'all') {
        const capacity = item.capacity;
        switch (filters.capacityFilter) {
          case 'small': if (capacity >= 100) return false; break;
          case 'medium': if (capacity < 100 || capacity > 500) return false; break;
          case 'large': if (capacity < 500 || capacity > 1000) return false; break;
          case 'xlarge': if (capacity <= 1000) return false; break;
        }
      }

      // Occupancy filter
      if (filters.occupancyFilter !== 'all') {
        const percentage = item.capacity > 0 ? (item.occupiedCapacity / item.capacity) * 100 : 0;
        switch (filters.occupancyFilter) {
          case 'empty': if (percentage > 0) return false; break;
          case 'low': if (percentage <= 0 || percentage > 30) return false; break;
          case 'medium': if (percentage <= 30 || percentage > 70) return false; break;
          case 'high': if (percentage <= 70 || percentage > 90) return false; break;
          case 'full': if (percentage <= 90) return false; break;
        }
      }

      return true;
    });
  };

  return {
    filters,
    setFilters,
    clearFilters,
    applyFilters,
  };
}
