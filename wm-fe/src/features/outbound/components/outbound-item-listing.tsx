'use client'

import { columns } from './inbound-item-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataOutboundOrderItemsQuery } from '@/lib/utils';
import { OutboundItemTable } from './inbound-item-tables';
import { getOutboundOrderItems } from '@/services/outboudOrder';

export default function OutboundOrderItemListingPage({ outboundOrderId }: { outboundOrderId: string }) {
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
        const queryString = buildODataOutboundOrderItemsQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
          outboundOrderId: outboundOrderId ?? undefined,
        });
        const data = await getOutboundOrderItems(queryString);
        console.log("Items: ",data)
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status, outboundOrderId]);

  return (
    <OutboundItemTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
