'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { OutboundOrder } from '@/models/models';
import { formatDate2 } from '@/lib/format';

export const columns: ColumnDef<OutboundOrder>[] = [
  {
    accessorKey: 'code',
    header: ({ column }: { column: Column<OutboundOrder, unknown> }) => (
      <DataTableColumnHeader column={column} title='Mã phiếu xuất' />
    ),
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['code']>()}</div>,
    enableSorting: false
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
    id: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<OutboundOrder['status']>();
      let label = 'Chờ duyệt';
      if (status === 1) label = 'Đã duyệt';
      if (status === 2) label = 'Đã giao';
      return <Badge>{label}</Badge>;
    },
    meta: {
      label: 'Danh mục',
      variant: 'multiSelect',
      options:  [
        { label: 'Chờ duyệt', value: "0" },
        { label: 'Đã duyệt', value: "1" },
        { label: 'Đã nhận', value: "2" },
      ],
    },
    enableColumnFilter: true,
    enableSorting: false
  },
  {
    accessorKey: 'totalAmount',
    id: 'totalAmount',
    header: 'Tổng tiền',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['totalAmount']>()}</div>,
    meta: {
      label: 'Giá trị đơn hàng',
      variant: 'multiSelect',
      options:  [
        { label: '>100M', value: "0" },
        { label: '<100M', value: "1" },
        { label: '>500M', value: "2" },
        { label: '>1000M', value: "3" },
        { label: '>2000M', value: "4" },
      ],
    },
    enableColumnFilter: true,
    enableSorting: false
  },
  {
    accessorKey: 'shippingAddress',
    header: 'Địa chỉ giao hàng',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrder['shippingAddress']>()}</div>,
  },
  {
    accessorKey: 'shippedDate',
    header: 'Ngày giao',
    cell: ({ cell }) => {
      const value = cell.getValue<OutboundOrder['shippedDate']>();
      return <div>{formatDate2(value)}</div>;
    },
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
    cell: ({ cell }) => {
      const value = cell.getValue<OutboundOrder['approvedById']>();
      return <div>{value ? value : 'Trống'}</div>;
    },
  },
  {
    accessorKey: 'approvedAt',
    header: 'Ngày duyệt',
    cell: ({ cell }) => {
      const value = cell.getValue<OutboundOrder['approvedAt']>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => {
      const value = cell.getValue<OutboundOrder['createdAt']>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    accessorKey: 'updatedAt',
    header: 'Ngày cập nhật',
    cell: ({ cell }) => {
      const value = cell.getValue<OutboundOrder['updatedAt']>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />, 
  },
]; 