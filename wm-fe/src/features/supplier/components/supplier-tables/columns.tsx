'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CheckCircle2, XCircle, Phone, UserCircle, Mail, MapPin } from 'lucide-react';
import { CellAction } from './cell-action';
import { Supplier } from '@/models/models';

const supplierTypeMap: Record<number, string> = {
  0: 'Nhà sản xuất',
  1: 'Nhà phân phối',
  2: 'Nhà bán buôn',
  3: 'Nhà bán lẻ',
  4: 'Nhà nhập khẩu',
  5: 'Nhà xuất khẩu',
  6: 'Nhà cung cấp dịch vụ',
};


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
    accessorKey: 'personCode',
    header: 'Mã khách hàng',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['personCode']>()}</div>,
  },
  {
    accessorKey: 'taxCode',
    header: 'Mã số thuế',
    cell: ({ cell }) => <div>{cell.getValue<Supplier['taxCode']>()}</div>,
  },
  {
    accessorKey: 'type',
    header: 'Loại nhà cung cấp',
    cell: ({ cell }) => {
      const value = cell.getValue<Supplier['type']>();
      return <div>{supplierTypeMap[value as unknown as number] ?? 'Không xác định'}</div>;
    },
  },
  {
    accessorKey: 'status',
    id: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<Supplier['status']>(); // 0 | 1
      const isActive = status === 0;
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
        { label: 'Hoạt động', value: '0' },
        { label: 'Không hoạt động', value: '1' },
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
