'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CheckCircle2, XCircle, Phone, UserCircle, Mail, MapPin } from 'lucide-react';
import { CellAction } from './cell-action';
import { Customer, Supplier } from '@/models/models';

export const columns: ColumnDef<Supplier>[] = [
  {
    accessorKey: 'name',
    id: 'name',
    header: ({ column }: { column: Column<Supplier, unknown> }) => (
      <DataTableColumnHeader column={column} title='Tên khách hàng' />
    ),
    cell: ({ cell }) => (
      <div className='flex items-center gap-2'>
        <UserCircle size={16} />
        {cell.getValue<Supplier['name']>()}
      </div>
    ),
    meta: {
      label: 'Tìm kiếm theo tên hoặc số điện thoại',
      placeholder: 'Tìm kiếm theo tên / số điện thoại...',
      variant: 'text',
      icon: UserCircle,
    },
    enableColumnFilter: true,
    enableSorting: false,
  },
  {
    accessorKey: 'email',
    header: 'Email',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['email']>()}</div>,
  },
  {
    accessorKey: 'phone',
    header: 'Số điện thoại',
    cell: ({ cell }) => (
      <div className='flex items-center gap-2'>
        <Phone size={16} />
        {cell.getValue<Supplier['phone']>()}
      </div>
    ),
  },
  {
    accessorKey: 'address',
    header: 'Địa chỉ',
    cell: ({ cell }) => (
      <div className='flex items-center gap-2'>
        <MapPin size={16} />
        {cell.getValue<Supplier['address']>()}
      </div>
    ),
  },
  {
    accessorKey: 'contactPerson',
    header: 'Người liên hệ',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['contactPerson']>()}</div>,
  },
  {
    accessorKey: 'supplierCode',
    header: 'Mã khách hàng',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['supplierCode']>()}</div>,
  },
  {
    accessorKey: 'taxCode',
    header: 'Mã số thuế',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['taxCode']>()}</div>,
  },
  {
    accessorKey: 'supplierType',
    header: 'Loại khách hàng',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['supplierType']>()}</div>,
  },
  {
    accessorKey: 'isActive',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const isActive = cell.getValue<Supplier['isActive']>();
      const Icon = isActive ? CheckCircle2 : XCircle;
      return (
        <Badge variant={isActive ? 'default' : 'destructive'} className='flex items-center gap-1'>
          <Icon size={12} />
          {isActive ? 'Hoạt động' : 'Không hoạt động'}
        </Badge>
      );
    },
    meta: {
      label: 'Trạng thái',
      variant: 'multiSelect',
      options:  [
        { label: 'Hoạt động', value: 'true' },
        { label: 'Không hoạt động', value: 'false' },
      ],
    },
    enableColumnFilter: true,
    enableSorting: false
  },
  {
    accessorKey: 'note',
    header: 'Ghi chú',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['note']>()}</div>,
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => {
      const date = new Date(cell.getValue<Supplier['createdAt']>());
      return <div>{date.toLocaleDateString()}</div>;
    },
  },
  {
    accessorKey: 'updatedAt',
    header: 'Ngày cập nhật',
    cell: ({ cell }) => {
      const date = new Date(cell.getValue<Supplier['updatedAt']>());
      return <div>{date.toLocaleDateString()}</div>;
    },
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />, // Passes the full Customer object
  },
];
