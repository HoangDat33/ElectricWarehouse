'use client'
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataInternalTransferQuery } from '@/lib/utils';
import { InternalTransferTable } from './internal-transfer-tables';
import { columns } from './internal-transfer-tables/columns';
import { getInternalTransfers } from '@/services/internal-transfer';

export default function InternalTransferListingPage() {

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
        const queryString = buildODataInternalTransferQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
        });
        const data = await getInternalTransfers(queryString);
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status]);

  return (
    <InternalTransferTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
