'use client';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Category } from '@/models/models';
import { Column, ColumnDef } from '@tanstack/react-table';
import { Text } from 'lucide-react';
import { CellAction } from './cell-action';

export const columns: ColumnDef<Category>[] = [
  {
    id: 'name',
    accessorKey: 'name',
    header: ({ column }: { column: Column<Category, unknown> }) => (
      <DataTableColumnHeader column={column} title='Tên danh mục' />
    ),
    cell: ({ cell }: { cell: any }) => <div>{cell.getValue()}</div>,
    meta: {
      label: 'Tên danh mục',
      placeholder: 'Tìm kiếm danh mục...',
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
    accessorKey: 'parentId',
    header: 'Danh mục cha',
    meta: {
      label: 'Danh mục cha'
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
