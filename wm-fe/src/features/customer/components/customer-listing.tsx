'use client'
import { CustomerTable } from './customer-tables';
import { columns } from './customer-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataCustomersQuery } from '@/lib/utils';
import { getCustomers } from '@/services/customer';

export default function CustomerListingPage() {

  const [totalItem, setTotalItem] = useState(0);
  const [data, setData] = useState<any[]>([]);
  // Showcasing the use of search params cache in nested RSCs
  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');

  useEffect(() => {
    const fetchCustomers = async () => {
      try {
        const queryString = buildODataCustomersQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
        });
        const data = await getCustomers(queryString);
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchCustomers();
  }, [search, page, limit, status]);

  return (
    <CustomerTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
