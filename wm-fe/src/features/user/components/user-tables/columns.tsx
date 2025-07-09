'use client';

import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CheckCircle2, XCircle, Phone, UserCircle, Mail, MapPin } from 'lucide-react';
import { CellAction } from './cell-action';
import { User } from '@/models/models';
import { HoverCard, HoverCardTrigger, HoverCardContent } from '@/components/ui/hover-card';

export const columns: ColumnDef<User>[] = [
  {
    accessorKey: 'fullName',
    id: 'name',
    header: ({ column }: { column: Column<User, unknown> }) => (
      <DataTableColumnHeader column={column} title='Họ tên' />
    ),
    cell: ({ cell }) => (
      <div className='flex items-center gap-2'>
        <UserCircle size={16} />
        {cell.getValue<User['fullName']>()}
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
    accessorKey: 'username',
    header: 'Tên đăng nhập',
    cell: ({ cell }) => <div>{cell.getValue<User['username']>()}</div>,
  },
  {
    accessorKey: 'email',
    header: 'Email',
    cell: ({ cell }) => (
      <div className='flex items-center gap-2'>
        <Mail size={16} />
        {cell.getValue<User['email']>()}
      </div>
    ),
  },
  {
    accessorKey: 'phone',
    header: 'Số điện thoại',
    cell: ({ cell }) => (
      <div className='flex items-center gap-2'>
        <Phone size={16} />
        {cell.getValue<User['phone']>()}
      </div>
    ),
  },
  {
    accessorKey: 'roleName',
    header: 'Vai trò',
    cell: ({ cell }) => <div className='capitalize'>{cell.getValue<User['roleName']>()}</div>,
  },
  {
    accessorKey: 'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<User['status']>();
      const isActive = status === 0;
      const Icon = isActive ? CheckCircle2 : XCircle;
      return (
        <Badge variant={isActive ? 'default' : 'destructive'} className='flex items-center gap-1'>
          <Icon size={12} />
          {isActive ? 'Active' : 'Inactive'}
        </Badge>
      );
    },
    meta: {
      label: 'Trạng thái',
      variant: 'multiSelect',
      options:  [
        { label: 'Hoạt động', value: "0" },
        { label: 'Không hoạt động', value: "1" },
      ],
    },
    enableColumnFilter: true,
    enableSorting: false
  },
  {
    accessorKey: 'zone',
    header: 'Khu vực đảm nhiệm',
    cell: ({ row }) => {
      const zones = row.original.zone;
      if (!zones || !Array.isArray(zones) || zones.length === 0) {
        return (
          <div className='flex items-center gap-2'>
            <MapPin size={16} />
            <span className="text-gray-400">N/A</span>
          </div>
        );
      }

      const firstZone = zones[0];
      const otherZones = zones.slice(1);

      return (
        <div className='flex items-center gap-2'>
          <MapPin size={16} />
          {otherZones.length > 0 ? (
            <HoverCard>
              <HoverCardTrigger asChild>
                <span
                  className="inline-flex items-center px-2 py-1 bg-gray-200 rounded text-xs font-medium cursor-pointer"
                  tabIndex={0}
                >
                  {firstZone.name}
                  <span className="ml-1 text-gray-500">+{otherZones.length}</span>
                </span>
              </HoverCardTrigger>
              <HoverCardContent>
                <div className="flex flex-col gap-1">
                  {otherZones.map((z: any) => (
                    <span
                      key={z.id}
                      className="px-2 py-1 bg-gray-100 rounded text-xs font-medium"
                    >
                      {z.name}
                    </span>
                  ))}
                </div>
              </HoverCardContent>
            </HoverCard>
          ) : (
            <span
              className="inline-flex items-center px-2 py-1 bg-gray-200 rounded text-xs font-medium"
            >
              {firstZone.name}
            </span>
          )}
        </div>
      );
    },
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => {
      const date = new Date(cell.getValue<User['createdAt']>());
      return <div>{date.toLocaleDateString()}</div>;
    },
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />,
  },
];
