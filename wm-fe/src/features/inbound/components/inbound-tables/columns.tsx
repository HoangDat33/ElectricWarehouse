'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { InboundOrder } from '@/models/models';
import { formatDate2 } from '@/lib/format';

export const columns: ColumnDef<InboundOrder>[] = [
  {
    accessorKey: 'code',
    header: ({ column }: { column: Column<InboundOrder, unknown> }) => (
      <DataTableColumnHeader column={column} title='Mã phiếu nhập' />
    ),
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['code']>()}</div>,
    enableSorting: false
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
    id: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<InboundOrder['status']>();
      let label = 'Chờ duyệt';
      if (status === 1) label = 'Đã duyệt';
      if (status === 2) label = 'Đã nhận';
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
    cell: ({ cell }) => <div>{cell.getValue<InboundOrder['totalAmount']>()}</div>,
    meta: {
      label: 'Giá trị đơn hàng',
      variant: 'multiSelect',
      options:  [
        { label: '<100M', value: "100" },
        { label: '<200M', value: "200" },
        { label: '<500M', value: "500" },
        { label: '<1000M', value: "4000" },
      ],
    },
    enableColumnFilter: true,
    enableSorting: false
  },
  {
    accessorKey: 'expectedDate',
    header: 'Ngày dự kiến',
    cell: ({ cell }) => <div>{formatDate2(cell.getValue<InboundOrder['expectedDate']>())}</div>,
  },
  {
    accessorKey: 'receivedDate',
    header: 'Ngày nhận',
    cell: ({ cell }) => <div>{formatDate2(cell.getValue<InboundOrder['receivedDate']>())}</div>,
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
    cell: ({ cell }) => {
      const value = cell.getValue<InboundOrder['approvedById']>();
      return <div>{value ? value : 'Trống'}</div>;
    },
  },
  {
    accessorKey: 'approvedAt',
    header: 'Ngày duyệt',
    cell: ({ cell }) => {
      const value = cell.getValue<InboundOrder['approvedAt']>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => {
      const value = cell.getValue<InboundOrder['createdAt']>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    accessorKey: 'updatedAt',
    header: 'Ngày cập nhật',
    cell: ({ cell }) => {
      const value = cell.getValue<InboundOrder['updatedAt']>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />, 
  },
];
