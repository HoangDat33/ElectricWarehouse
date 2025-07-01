'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { Product } from '@/models/models';

export function columns(categoryOptions: any[]): ColumnDef<Product>[] {
  return [
    {
      accessorKey: 'sku',
      header: 'SKU',
      meta: {
        label: 'Mã sản phẩm'
      }
    },
    {
      accessorKey: 'name',
      header: ({ column }: { column: Column<Product, unknown> }) => (
        <DataTableColumnHeader column={column} title='Tên sản phẩm' />
      ),
      cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
      meta: {
        label: 'Tên sản phẩm',
        placeholder: 'Tìm kiếm sản phẩm',
        variant: 'text'
      },
      enableColumnFilter: true,
      enableSorting: false
    },
    {
      accessorKey: 'category',
      header: ({ column }: { column: Column<Product, unknown> }) => (
        <DataTableColumnHeader column={column} title='Danh mục' />
      ),
      cell: ({ cell }) => {
        const category = cell.getValue() as { name?: string };
        return <Badge variant='outline'>{category?.name}</Badge>;
      },
      meta: {
        label: 'Danh mục',
        variant: 'multiSelect',
        options: categoryOptions
      },
      enableColumnFilter: true,
      enableSorting: false
    },
    {
      accessorKey: 'price',
      header: 'Giá',
      cell: ({ cell }) => <span>{Number(cell.getValue()).toLocaleString('vi-VN')} đ</span>,
      meta: {
        label: 'Giá'
      }
    },
    {
      accessorKey: 'unit',
      header: 'Đơn vị',
      meta: {
        label: 'Đơn vị'
      }
    },
    {
      accessorKey: 'barcode',
      header: 'Mã vạch',
      meta: {
        label: 'Mã vạch'
      }
    },
    {
      accessorKey: 'batchTracking',
      header: 'Theo lô',
      cell: ({ cell }) => (cell.getValue() ? 'Có' : 'Không'),
      meta: {
        label: 'Theo lô'
      }
    },
    {
      accessorKey: 'description',
      header: 'Mô tả',
      meta: {
        label: 'Mô tả'
      }
    },
    {
      accessorKey: 'createdAt',
      header: 'Ngày tạo',
      cell: ({ cell }) => {
        const value = cell.getValue();
        if (typeof value === 'string' || typeof value === 'number' || value instanceof Date) {
          const date = new Date(value);
          return date.toLocaleDateString('vi-VN');
        }
        return 'Invalid Date';
      },
      meta: {
        label: 'Ngày tạo'
      }
    },
    {
      id: 'actions',
      header: 'Action',
      cell: ({ row }) => <CellAction data={row.original as any} />,
      meta: {
        label: 'Thao tác'
      }
    }
  ];
}
