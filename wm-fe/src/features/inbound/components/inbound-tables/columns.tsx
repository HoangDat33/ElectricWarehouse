'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { InboundOrder } from '@/models/models';

export const columns: ColumnDef<InboundOrder>[] = [
  {
    accessorKey: 'code',
    header: ({ column }: { column: Column<InboundOrder, unknown> }) => (
      <DataTableColumnHeader column={column} title='Mã phiếu nhập' />
    ),
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['code']>()}</div>,
  },
  {
    accessorKey: 'supplier.name',
    id: 'name',
    header: 'Tên nhà cung cấp',
    cell: ({ row }) => <div>{row.original.supplier?.name || ''}</div>,
    meta: {
      label: 'Tìm kiếm theo nhà cung cấp',
      placeholder: 'Nhập tên nhà cung cấp...',
      variant: 'text',
    },
    enableColumnFilter: true,
  },
  {
    accessorKey: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<InboundOrder['status']>();
      let label = 'Chờ duyệt';
      if (status === 1) label = 'Đã duyệt';
      if (status === 2) label = 'Đã nhận';
      return <Badge>{label}</Badge>;
    },
  },
  {
    accessorKey: 'totalAmount',
    header: 'Tổng tiền',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['totalAmount']>()}</div>,
  },
  {
    accessorKey: 'expectedDate',
    header: 'Ngày dự kiến',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['expectedDate']>()}</div>,
  },
  {
    accessorKey: 'receivedDate',
    header: 'Ngày nhận',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['receivedDate']>()}</div>,
  },
  {
    accessorKey: 'note',
    header: 'Ghi chú',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['note']>()}</div>,
  },
  {
    accessorKey: 'createdById',
    header: 'Người tạo',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['createdById']>()}</div>,
  },
  {
    accessorKey: 'approvedById',
    header: 'Người duyệt',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['approvedById']>()}</div>,
  },
  {
    accessorKey: 'approvedAt',
    header: 'Ngày duyệt',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['approvedAt']>()}</div>,
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['createdAt']>()}</div>,
  },
  {
    accessorKey: 'updatedAt',
    header: 'Ngày cập nhật',
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['updatedAt']>()}</div>,
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />, 
  },
];
