'use client'
import { OutboundTable } from './outbound-tables';
import { columns } from './outbound-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataOutboundOrdersQuery } from '@/lib/utils';
import { getOutboundOrderForCustomer } from '@/services/outboudOrder';

export default function OutboundOrderListingForCustomerPage({ customerId }: { customerId: string }) {

  const [totalItem, setTotalItem] = useState(0);
  const [data, setData] = useState<any[]>([]);
  // Showcasing the use of search params cache in nested RSCs
  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');
  const [totalAmount] = useQueryState('totalAmount');
  useEffect(() => {
    const fetchUsers = async () => {
      try {
        const queryString = buildODataOutboundOrdersQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
          totalAmount: totalAmount ?? undefined,
        });
        const data = await getOutboundOrderForCustomer(customerId, queryString);
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status, totalAmount]);

  return (
    <OutboundTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
