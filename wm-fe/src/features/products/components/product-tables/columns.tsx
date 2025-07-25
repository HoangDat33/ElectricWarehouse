'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { Product } from '@/models/models';

export function columns(categoryOptions: any[]): ColumnDef<Product>[] {
  return [
    {
      accessorKey: 'serialNumber',
      header: 'Số seri',
      cell: ({ cell }) => <span>{cell.getValue<string>()}</span>,
      meta: {
        label: 'Số seri'
      }
    },
    {
      accessorKey: 'sku',
      header: 'Mã lưu kho',
      cell: ({ cell }) => <span>{cell.getValue<string>()}</span>,
      meta: {
        label: 'Mã lưu kho'
      }
    },
    {
      accessorKey: 'name',
      id: 'name',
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
      accessorKey: 'status',
      id: 'status',
      header: 'Trạng thái',
      cell: ({ cell }) => {
        const value = cell.getValue<number>();
        let label = '';
        let color: 'default' | 'outline' | 'destructive' = 'default';
        switch (value) {
          case 0:
            label = 'Không hoạt động';
            color = 'destructive';
            break;
          case 1:
            label = 'Hoạt động';
            color = 'default';
            break;
          case 2:
            label = 'Tạm dừng';
            color = 'outline';
            break;
          default:
            label = 'Không xác định';
            color = 'outline';
        }
        return <Badge variant={color}>{label}</Badge>;
      },
      meta: {
        label: 'Trạng thái',
        variant: 'multiSelect',
        options: [
          { label: 'Hoạt động', value: '1' },
          { label: 'Không hoạt động', value: '0' },
          { label: 'Tạm dừng', value: '2' }
        ]
      },
      enableColumnFilter: true,
      enableSorting: false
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
      accessorKey: 'warrantyPeriod', // Đúng với model và dữ liệu trả về
      header: 'Ngày bảo hành',
      cell: ({ cell }) => {
        const value = cell.getValue();
        if (!value || (typeof value !== 'string' && typeof value !== 'number')) return '';
        // Handle both ISO and yyyy-MM-dd formats
        let date = new Date(value);
        if (isNaN(date.getTime()) && typeof value === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(value)) {
          const [y, m, d] = value.split('-');
          date = new Date(Number(y), Number(m) - 1, Number(d));
        }
        return isNaN(date.getTime()) ? '' : date.toLocaleDateString('vi-VN');
      },
      meta: {
        label: 'Ngày bảo hành'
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
