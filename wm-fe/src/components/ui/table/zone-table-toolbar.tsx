'use client';

import { Cross2Icon } from '@radix-ui/react-icons';
import { Table } from '@tanstack/react-table';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { DataTableFacetedFilter } from './data-table-faceted-filter';
import { DataTableViewOptions } from './data-table-view-options';
import { ZoneStatus } from '@/constants/status';
import { useQueryState } from 'nuqs';

interface ZoneTableToolbarProps<TData> {
  table: Table<TData>;
}

const zoneStatuses = [
  {
    label: "Hoạt động",
    value: "0",
  },
  {
    label: "Không hoạt động",
    value: "1",
  },
];

export function ZoneTableToolbar<TData>({
  table,
}: ZoneTableToolbarProps<TData>) {
  const [search, setSearch] = useQueryState('q', { defaultValue: '' });
  const [statusFilter, setStatusFilter] = useQueryState('status', { defaultValue: '' });
  
  const isFiltered = search !== '' || statusFilter !== '';

  return (
    <div className="flex items-center justify-between">
      <div className="flex flex-1 items-center space-x-2">
        <Input
          placeholder="Tìm kiếm theo tên khu vực..."
          value={search}
          onChange={(event) => setSearch(event.target.value)}
          className="h-8 w-[150px] lg:w-[250px]"
        />
        
        <select
          value={statusFilter}
          onChange={(event) => setStatusFilter(event.target.value)}
          className="h-8 px-2 border border-input bg-background text-sm rounded-md"
        >
          <option value="">Tất cả trạng thái</option>
          {zoneStatuses.map((status) => (
            <option key={status.value} value={status.value}>
              {status.label}
            </option>
          ))}
        </select>
        
        {isFiltered && (
          <Button
            variant="ghost"
            onClick={() => {
              setSearch('');
              setStatusFilter('');
            }}
            className="h-8 px-2 lg:px-3"
          >
            Reset
            <Cross2Icon className="ml-2 h-4 w-4" />
          </Button>
        )}
      </div>
      <DataTableViewOptions table={table} />
    </div>
  );
}
