'use client'
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataInternalTransferItemQuery } from '@/lib/utils';
import { getInternalTransfersItem } from '@/services/internal-transfer';
import { InternalTransferItemTable } from './internal-transfer-item-tables';
import { columns } from './internal-transfer-item-tables/columns';

export default function InternalTransferItemListingPage({ internalTransferId }: { internalTransferId: string }) {

  const [totalItem, setTotalItem] = useState(0);
  const [data, setData] = useState<any[]>([]);
  // Showcasing the use of search params cache in nested RSCs
  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');

  useEffect(() => {
    const fetchUsers = async () => {
      try {
        const queryString = buildODataInternalTransferItemQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
          internalTransferId: internalTransferId
        });
        const data = await getInternalTransfersItem(queryString);
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status]);

  return (
    <InternalTransferItemTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
