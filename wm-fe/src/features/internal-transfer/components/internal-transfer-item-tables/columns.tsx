'use client';

import { ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { InternalTransferItem } from '@/models/models';

export const columns: ColumnDef<InternalTransferItem>[] = [
  {
    accessorKey: 'productID',
    header: 'Mã sản phẩm',
    cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
  },
  {
    accessorKey: 'product.name',
    id: 'productName',
    header: 'Tên sản phẩm',
    cell: ({ row }) => <div>{row.original.productID}</div>,
    meta: {
      label: 'Tìm kiếm theo tên sản phẩm',
      placeholder: 'Nhập tên sản phẩm...',
      variant: 'text',
    },
    enableColumnFilter: true,
  },
  {
    accessorKey: 'formZoneID',
    header: 'Từ kho',
    cell: ({ row }) => <div>{row.original.formZoneID}</div>,
  },
  {
    accessorKey: 'toZoneID',
    header: 'Tới kho',
    cell: ({ row }) => <div>{row.original.toZoneID}</div>,
  },
  {
    accessorKey: 'quantity',
    header: 'Số lượng',
    cell: ({ cell }) => <div>{cell.getValue<number>()}</div>,
  },
  {
    accessorKey: 'itemNote',
    header: 'Ghi chú',
    cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
  },
  {
    accessorKey: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<number>();
      const label =
        status === 1 ? 'Đã duyệt' : status === 2 ? 'Đã nhận' : 'Chờ duyệt';
      return <div>{label}</div>;
    },
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />,
  },
];
