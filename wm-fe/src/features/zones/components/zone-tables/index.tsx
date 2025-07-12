'use client';

import { SimpleDataTable } from '@/components/ui/table/simple-data-table';
import { ZoneTableToolbar } from '@/components/ui/table/zone-table-toolbar';
import { useDataTable } from '@/hooks/use-data-table';
import { Zone } from '@/models/models';
import { ColumnDef } from '@tanstack/react-table';
import { parseAsInteger, useQueryState } from 'nuqs';

interface ZoneTableProps<TData, TValue> {
  data: TData[];
  totalItems: number;
  columns: ColumnDef<TData, TValue>[];
  onRefresh?: () => void;
}

export function ZoneTable<TData, TValue>({
  data,
  totalItems,
  columns,
  onRefresh
}: ZoneTableProps<TData, TValue>) {
  const [pageSize] = useQueryState('perPage', parseAsInteger.withDefault(10));
  const pageCount = Math.ceil(totalItems / pageSize);

  const { table } = useDataTable({
    data,
    columns,
    pageCount: pageCount,
    shallow: false, // Setting to false triggers a network request with the updated querystring
    debounceMs: 500
  });

  return (
    <SimpleDataTable table={table}>
      <ZoneTableToolbar table={table} />
    </SimpleDataTable>
  );
}
