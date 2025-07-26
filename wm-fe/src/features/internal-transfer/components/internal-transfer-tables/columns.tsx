import { Badge } from '@/components/ui/badge';
import { DataTableColumnHeader } from '@/components/ui/table/data-table-column-header';
import { Column, ColumnDef } from '@tanstack/react-table';
import { CellAction } from './cell-action';
import { InternalTransfer } from '@/models/models';
import { formatDate2 } from '@/lib/format';

export const columns: ColumnDef<InternalTransfer>[] = [
  {
    accessorKey: 'code',
    id: 'name',
    header: ({ column }: { column: Column<InternalTransfer, unknown> }) => (
      <DataTableColumnHeader column={column} title="Mã phiếu chuyển" />
    ),
    cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
    meta: {
      label: 'Tìm kiếm theo mã vận chuyển',
      placeholder: 'Nhập mã vận chuyển',
      variant: 'text',
    },
    enableColumnFilter: true,
    enableSorting: false,
  },
  {
    accessorKey: 'status',
    id:'status',
    header: 'Trạng thái',
    cell: ({ cell }) => {
      const status = cell.getValue<number>();
      let label = 'Chờ duyệt';
      if (status === 1) label = 'Đã duyệt';
      if (status === 2) label = 'Đã nhận';
      return <Badge>{label}</Badge>;
    },
    meta: {
      label: 'Trạng thái',
      variant: 'multiSelect',
      options: [
        { label: 'Chờ duyệt', value: '0' },
        { label: 'Đã duyệt', value: '1' },
        { label: 'Đã nhận', value: '2' },
      ],
    },
    enableColumnFilter: true,
    enableSorting: false,
  },
  {
    accessorKey: 'transferDate',
    header: 'Ngày chuyển',
    cell: ({ cell }) => <div>{formatDate2(cell.getValue<string>())}</div>,
  },
  {
    accessorKey: 'note',
    header: 'Ghi chú',
    cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
  },
  {
    accessorKey: 'createdByID',
    header: 'Người tạo',
    cell: ({ cell }) => <div>{cell.getValue<string>()}</div>,
  },
  {
    accessorKey: 'approvedBy',
    header: 'Người duyệt',
    cell: ({ cell }) => {
      const value = cell.getValue<string | null>();
      return <div>{value ?? 'Trống'}</div>;
    },
  },
  {
    accessorKey: 'approvedAt',
    header: 'Ngày duyệt',
    cell: ({ cell }) => {
      const value = cell.getValue<string | null>();
      return <div>{value ? formatDate2(value) : 'Chưa duyệt'}</div>;
    },
  },
  {
    accessorKey: 'createdAt',
    header: 'Ngày tạo',
    cell: ({ cell }) => {
      const value = cell.getValue<string>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    accessorKey: 'updatedAt',
    header: 'Ngày cập nhật',
    cell: ({ cell }) => {
      const value = cell.getValue<string>();
      return <div>{formatDate2(value)}</div>;
    },
  },
  {
    id: 'Thao tác',
    header: 'Thao tác',
    cell: ({ row }) => <CellAction data={row.original} />,
  },
];
