'use client';

import { ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { OutboundOrderItem } from '@/models/models';

export const columns: ColumnDef<OutboundOrderItem>[] = [
  {
    accessorKey: 'productName',
    id: 'productName',
    header: 'Tên sản phẩm',
    cell: ({ row }) => <div>{row.original.product?.name || ''}</div>,
    meta: {
      label: 'Tìm kiếm theo tên sản phẩm',
      placeholder: 'Nhập tên sản phẩm...',
      variant: 'text',
    },
    enableColumnFilter: true,
  },
  {
    accessorKey: 'productId',
    header: 'Mã sản phẩm',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrderItem['productId']>()}</div>,
  },
  {
    accessorKey: 'zoneId',
    header: 'Kho (Zone)',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrderItem['zoneId']>()}</div>,
  },
  {
    accessorKey: 'quantity',
    header: 'Số lượng',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrderItem['quantity']>()}</div>,
  },
  {
    accessorKey: 'unitPrice',
    header: 'Đơn giá',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrderItem['unitPrice']>()}</div>,
  },
  {
    accessorKey: 'batchNumber',
    header: 'Số lô',
    cell: ({ cell }) => <div>{cell.getValue<OutboundOrderItem['batchNumber']>()}</div>,
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />,
  },
];
