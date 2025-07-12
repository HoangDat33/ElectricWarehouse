'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Zone } from '@/models/models';
import { formatNumber } from '@/lib/format';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-actions';
import { formatZoneStatus, getZoneStatusColor } from '../../lib/zone-utils';
import { ZoneStatus } from '@/constants/status';

import { formatDateTime, getRelativeTime } from '@/lib/date';

export const createColumns = (onRefresh?: () => void): ColumnDef<Zone>[] => [
  {
    accessorKey: 'name',
    header: ({ column }: { column: Column<Zone, unknown> }) => (
      <DataTableColumnHeader column={column} title='Tên khu vực' />
    ),
    cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
  },
  {
    accessorKey: 'description',
    header: 'Mô tả',
    cell: ({ row }) => <div className="max-w-[200px] truncate">{row.original.description}</div>,
  },
  {
    accessorKey: 'capacity',
    header: ({ column }: { column: Column<Zone, unknown> }) => (
      <DataTableColumnHeader column={column} title='Sức chứa tối đa' />
    ),
    cell: ({ cell }) => <div>{formatNumber(cell.getValue<number>())}</div>,
  },
  {
    accessorKey: 'occupiedCapacity',
    header: ({ column }: { column: Column<Zone, unknown> }) => (
      <DataTableColumnHeader column={column} title='Đã sử dụng' />
    ),
    cell: ({ row }) => {
      const capacity = parseFloat(row.original.capacity.toString());
      const occupied = parseFloat(row.original.occupiedCapacity.toString());
      const percentage = capacity > 0 ? (occupied / capacity) * 100 : 0;
      
      let badgeVariant: "default" | "destructive" | "outline" = "default";
      if (percentage >= 90) {
        badgeVariant = "destructive";
      } else if (percentage >= 70) {
        badgeVariant = "outline";
      }
      
      return (
        <div className="flex items-center gap-2">
          <span>{formatNumber(occupied)}</span>
          <Badge variant={badgeVariant}>
            {percentage.toFixed(1)}%
          </Badge>
        </div>
      );
    },
  },
  {
    accessorKey: 'status',
    header: ({ column }) => (
      <DataTableColumnHeader column={column} title='Trạng thái' />
    ),
    cell: ({ row }) => {
      const status = row.original.status;
      return (
        <Badge className={getZoneStatusColor(status)}>
          {formatZoneStatus(status)}
        </Badge>
      );
    },
  },
  {
    accessorKey: 'updatedAt',
    header: ({ column }: { column: Column<Zone, unknown> }) => (
      <DataTableColumnHeader column={column} title='Cập nhật lúc' />
    ),
    cell: ({ row }) => {
      const dateString = row.original.updatedAt;
      return (
        <div className="flex flex-col">
          <span>{getRelativeTime(dateString)}</span>
          <span className="text-xs text-muted-foreground">
            {formatDateTime(dateString)}
          </span>
        </div>
      );
    },
  },
  {
    id: 'actions',
    cell: ({ row }) => <CellAction data={row.original} onRefresh={onRefresh} />,
  },
];
