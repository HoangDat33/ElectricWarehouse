'use client';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Category } from '@/models/models';
import { Column, ColumnDef } from '@tanstack/react-table';
import { Text } from 'lucide-react';
import { CellAction } from './cell-action';
import { format } from 'date-fns';
import { vi } from 'date-fns/locale';

export const columns: ColumnDef<Category>[] = [
  {
    id: 'name',
    accessorKey: 'name',
    header: ({ column }: { column: Column<Category, unknown> }) => (
      <DataTableColumnHeader column={column} title='Tên sản phẩm' />
    ),
    cell: ({ cell }: { cell: any }) => <div>{cell.getValue()}</div>,
    meta: {
      label: 'Tên thể loại sản phẩm',
      placeholder: 'Tìm kiếm thể loại sản phẩm',
      variant: 'text',
      icon: Text
    },
    enableColumnFilter: true,
    enableSorting: false,
  },
  {
    accessorKey: 'description',
    header: 'Mô tả',
    meta: {
      label: 'Mô tả',
    }
  },
  {
    id: 'actions',
    header: "Action",
    cell: ({ row }: { row: any }) => <CellAction data={row.original} />,
    meta: {
      label: 'Thao tác',
    }
  }
];
