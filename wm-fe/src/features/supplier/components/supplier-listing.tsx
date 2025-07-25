'use client'
import { SupplierTable } from './supplier-tables';
import { columns } from './supplier-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataSuppliersQuery } from '@/lib/utils';
import { getSuppliers } from '@/services/supplier';

export default function SupplierListingPage() {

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
        const queryString = buildODataSuppliersQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
        });
        const data = await getSuppliers(queryString);
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchCustomers();
  }, [search, page, limit, status]);

  return (
    <SupplierTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
