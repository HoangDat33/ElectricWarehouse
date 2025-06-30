'use client'

import { columns } from './inbound-item-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataInboundOrderItemsQuery } from '@/lib/utils';
import { getInboundOrderItems } from '@/services/inboundOrder';
import { InboundItemTable } from './inbound-item-tables';

export default function InboundOrderItemListingPage({ inboundOrderId }: { inboundOrderId: string }) {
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
        const queryString = buildODataInboundOrderItemsQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
          inboundOrderId: inboundOrderId ?? undefined,
        });
        const data = await getInboundOrderItems(queryString);
        console.log("Items: ",data)
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status, inboundOrderId]);

  return (
    <InboundItemTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
