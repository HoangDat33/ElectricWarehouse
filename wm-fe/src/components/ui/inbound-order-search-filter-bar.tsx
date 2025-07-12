'use client';

import React from 'react';
import { Search, X, Filter, SlidersHorizontal, Package, CalendarDays, User, DollarSign } from 'lucide-react';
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
import { Calendar } from '@/components/ui/calendar';
import { format } from 'date-fns';
import { vi } from 'date-fns/locale';

interface InboundOrderFilterState {
  globalFilter: string;
  statusFilter: string;
  supplierFilter: string;
  dateRangeFilter: string;
  amountRangeFilter: string;
  approvalFilter: string;
  dateFrom?: Date;
  dateTo?: Date;
}

interface InboundOrderSearchFilterBarProps {
  filters: InboundOrderFilterState;
  onFiltersChange: (filters: InboundOrderFilterState) => void;
  onClearFilters: () => void;
  totalItems: number;
  filteredItems: number;
  suppliers?: { id: string; name: string }[];
}

export function InboundOrderSearchFilterBar({
  filters,
  onFiltersChange,
  onClearFilters,
  totalItems,
  filteredItems,
  suppliers = [],
}: InboundOrderSearchFilterBarProps) {
  const {
    globalFilter,
    statusFilter,
    supplierFilter,
    dateRangeFilter,
    amountRangeFilter,
    approvalFilter,
    dateFrom,
    dateTo,
  } = filters;

  const updateFilter = (key: keyof InboundOrderFilterState, value: any) => {
    onFiltersChange({ ...filters, [key]: value });
  };

  const hasFilters =
    globalFilter ||
    statusFilter !== 'all' ||
    supplierFilter !== 'all' ||
    dateRangeFilter !== 'all' ||
    amountRangeFilter !== 'all' ||
    approvalFilter !== 'all' ||
    dateFrom ||
    dateTo;

  const activeFiltersCount = [
    statusFilter !== 'all',
    supplierFilter !== 'all',
    dateRangeFilter !== 'all',
    amountRangeFilter !== 'all',
    approvalFilter !== 'all',
    dateFrom || dateTo,
  ].filter(Boolean).length;

  const getStatusBadge = (status: string) => {
    const statusConfig = {
      pending: { color: 'bg-yellow-500', label: 'Chờ xử lý' },
      received: { color: 'bg-blue-500', label: 'Đã nhận' },
      completed: { color: 'bg-green-500', label: 'Hoàn tất' },
      canceled: { color: 'bg-red-500', label: 'Đã hủy' },
    };
    const config = statusConfig[status as keyof typeof statusConfig];
    return config ? (
      <div className="flex items-center gap-2">
        <div className={`w-2 h-2 ${config.color} rounded-full`}></div>
        {config.label}
      </div>
    ) : status;
  };

  return (
    <Card>
      <CardHeader className="pb-4">
        <div className="flex items-center justify-between">
          <CardTitle className="flex items-center gap-2">
            <Package className="h-5 w-5" />
            Tìm kiếm & Bộ lọc Phiếu nhập kho
          </CardTitle>
          <div className="text-sm text-muted-foreground">
            Hiển thị {filteredItems} / {totalItems} phiếu nhập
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
                placeholder="Tìm kiếm theo mã phiếu, ghi chú..."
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
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Tất cả trạng thái</SelectItem>
                <SelectItem value="pending">{getStatusBadge('pending')}</SelectItem>
                <SelectItem value="received">{getStatusBadge('received')}</SelectItem>
                <SelectItem value="completed">{getStatusBadge('completed')}</SelectItem>
                <SelectItem value="canceled">{getStatusBadge('canceled')}</SelectItem>
              </SelectContent>
            </Select>
          </div>

          {/* Supplier Filter */}
          <div className="w-full lg:w-[200px]">
            <Select value={supplierFilter} onValueChange={(value) => updateFilter('supplierFilter', value)}>
              <SelectTrigger className="h-10">
                <SelectValue placeholder="Nhà cung cấp" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="all">Tất cả nhà cung cấp</SelectItem>
                {suppliers.map((supplier) => (
                  <SelectItem key={supplier.id} value={supplier.id}>
                    <div className="flex items-center gap-2">
                      <User className="h-4 w-4" />
                      {supplier.name}
                    </div>
                  </SelectItem>
                ))}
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
            <PopoverContent className="w-96" align="end">
              <div className="space-y-4">
                <div>
                  <h4 className="font-medium mb-3">Bộ lọc nâng cao</h4>
                </div>

                <Separator />

                {/* Date Range Filter */}
                <div className="space-y-2">
                  <Label className="flex items-center gap-2">
                    <CalendarDays className="h-4 w-4" />
                    Khoảng thời gian
                  </Label>
                  <Select 
                    value={dateRangeFilter} 
                    onValueChange={(value) => updateFilter('dateRangeFilter', value)}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Chọn khoảng thời gian" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="all">Tất cả</SelectItem>
                      <SelectItem value="today">Hôm nay</SelectItem>
                      <SelectItem value="yesterday">Hôm qua</SelectItem>
                      <SelectItem value="this_week">Tuần này</SelectItem>
                      <SelectItem value="last_week">Tuần trước</SelectItem>
                      <SelectItem value="this_month">Tháng này</SelectItem>
                      <SelectItem value="last_month">Tháng trước</SelectItem>
                      <SelectItem value="custom">Tùy chọn</SelectItem>
                    </SelectContent>
                  </Select>
                  
                  {dateRangeFilter === 'custom' && (
                    <div className="flex gap-2">
                      <Popover>
                        <PopoverTrigger asChild>
                          <Button variant="outline" className="flex-1 justify-start text-left font-normal">
                            <CalendarDays className="mr-2 h-4 w-4" />
                            {dateFrom ? format(dateFrom, 'dd/MM/yyyy', { locale: vi }) : 'Từ ngày'}
                          </Button>
                        </PopoverTrigger>
                        <PopoverContent className="w-auto p-0" align="start">
                          <Calendar
                            mode="single"
                            selected={dateFrom}
                            onSelect={(date) => updateFilter('dateFrom', date)}
                            initialFocus
                            locale={vi}
                          />
                        </PopoverContent>
                      </Popover>
                      
                      <Popover>
                        <PopoverTrigger asChild>
                          <Button variant="outline" className="flex-1 justify-start text-left font-normal">
                            <CalendarDays className="mr-2 h-4 w-4" />
                            {dateTo ? format(dateTo, 'dd/MM/yyyy', { locale: vi }) : 'Đến ngày'}
                          </Button>
                        </PopoverTrigger>
                        <PopoverContent className="w-auto p-0" align="start">
                          <Calendar
                            mode="single"
                            selected={dateTo}
                            onSelect={(date) => updateFilter('dateTo', date)}
                            initialFocus
                            locale={vi}
                          />
                        </PopoverContent>
                      </Popover>
                    </div>
                  )}
                </div>

                {/* Amount Range Filter */}
                <div className="space-y-2">
                  <Label className="flex items-center gap-2">
                    <DollarSign className="h-4 w-4" />
                    Khoảng giá trị
                  </Label>
                  <Select 
                    value={amountRangeFilter} 
                    onValueChange={(value) => updateFilter('amountRangeFilter', value)}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Chọn khoảng giá trị" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="all">Tất cả</SelectItem>
                      <SelectItem value="under_1m">Dưới 1 triệu</SelectItem>
                      <SelectItem value="1m_5m">1-5 triệu</SelectItem>
                      <SelectItem value="5m_10m">5-10 triệu</SelectItem>
                      <SelectItem value="10m_50m">10-50 triệu</SelectItem>
                      <SelectItem value="over_50m">Trên 50 triệu</SelectItem>
                    </SelectContent>
                  </Select>
                </div>

                {/* Approval Status Filter */}
                <div className="space-y-2">
                  <Label>Trạng thái duyệt</Label>
                  <Select 
                    value={approvalFilter} 
                    onValueChange={(value) => updateFilter('approvalFilter', value)}
                  >
                    <SelectTrigger>
                      <SelectValue placeholder="Chọn trạng thái duyệt" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="all">Tất cả</SelectItem>
                      <SelectItem value="pending_approval">Chờ duyệt</SelectItem>
                      <SelectItem value="approved">Đã duyệt</SelectItem>
                      <SelectItem value="rejected">Từ chối</SelectItem>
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
                Trạng thái: {statusFilter === 'pending' ? 'Chờ xử lý' : 
                           statusFilter === 'received' ? 'Đã nhận' : 
                           statusFilter === 'completed' ? 'Hoàn tất' : 'Đã hủy'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('statusFilter', 'all')}
                />
              </Badge>
            )}
            {supplierFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                NCC: {suppliers.find(s => s.id === supplierFilter)?.name || supplierFilter}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('supplierFilter', 'all')}
                />
              </Badge>
            )}
            {dateRangeFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Thời gian: {dateRangeFilter === 'today' ? 'Hôm nay' : 
                           dateRangeFilter === 'this_week' ? 'Tuần này' : 
                           dateRangeFilter === 'this_month' ? 'Tháng này' : 
                           dateRangeFilter === 'custom' ? 'Tùy chọn' : dateRangeFilter}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('dateRangeFilter', 'all')}
                />
              </Badge>
            )}
            {amountRangeFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Giá trị: {amountRangeFilter === 'under_1m' ? 'Dưới 1M' : 
                         amountRangeFilter === '1m_5m' ? '1-5M' : 
                         amountRangeFilter === '5m_10m' ? '5-10M' : 
                         amountRangeFilter === '10m_50m' ? '10-50M' : 'Trên 50M'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('amountRangeFilter', 'all')}
                />
              </Badge>
            )}
            {approvalFilter !== 'all' && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Duyệt: {approvalFilter === 'pending_approval' ? 'Chờ duyệt' : 
                       approvalFilter === 'approved' ? 'Đã duyệt' : 'Từ chối'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => updateFilter('approvalFilter', 'all')}
                />
              </Badge>
            )}
            {(dateFrom || dateTo) && (
              <Badge variant="secondary" className="flex items-center gap-1">
                Ngày: {dateFrom ? format(dateFrom, 'dd/MM', { locale: vi }) : '...'} - {dateTo ? format(dateTo, 'dd/MM', { locale: vi }) : '...'}
                <X 
                  className="h-3 w-3 cursor-pointer" 
                  onClick={() => {
                    updateFilter('dateFrom', undefined);
                    updateFilter('dateTo', undefined);
                  }}
                />
              </Badge>
            )}
          </div>
        )}
      </CardContent>
    </Card>
  );
}
