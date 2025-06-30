'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { OutboundOrder } from '@/models/models';

export const columns: ColumnDef<OutboundOrder>[] = [
  {
    accessorKey: 'code',
    header: ({ column }: { column: Column<OutboundOrder, unknown> }) => (
      <DataTableColumnHeader column={column} title='Mã phiếu xuất' />
    ),
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['code']>()}</div>,
  },
  {
    accessorKey: 'customer.name',
    id: 'name',
    header: 'Tên khách hàng',
    cell: ({ row }) => <div>{row.original.customer?.name || ''}</div>,
    meta: {
      label: 'Tìm kiếm theo khách hàng',
      placeholder: 'Nhập tên khách hàng...',
      variant: 'text',
    },
    enableColumnFilter: true,
  },
  {
    accessorKey: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<OutboundOrder['status']>();
      let label = 'Chờ duyệt';
      if (status === 1) label = 'Đã duyệt';
      if (status === 2) label = 'Đã giao';
      return <Badge>{label}</Badge>;
    },
  },
  {
    accessorKey: 'totalAmount',
    header: 'Tổng tiền',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['totalAmount']>()}</div>,
  },
  {
    accessorKey: 'shippingAddress',
    header: 'Địa chỉ giao hàng',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['shippingAddress']>()}</div>,
  },
  {
    accessorKey: 'shippedDate',
    header: 'Ngày giao',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['shippedDate']>()}</div>,
  },
  {
    accessorKey: 'note',
    header: 'Ghi chú',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['note']>()}</div>,
  },
  {
    accessorKey: 'createdById',
    header: 'Người tạo',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['createdById']>()}</div>,
  },
  {
    accessorKey: 'approvedById',
    header: 'Người duyệt',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['approvedById']>()}</div>,
  },
  {
    accessorKey: 'approvedAt',
    header: 'Ngày duyệt',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['approvedAt']>()}</div>,
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['createdAt']>()}</div>,
  },
  {
    accessorKey: 'updatedAt',
    header: 'Ngày cập nhật',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['updatedAt']>()}</div>,
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />, 
  },
]; 