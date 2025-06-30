'use client'
import { UserTable } from './user-tables';
import { columns } from './user-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { getUsers } from '@/services/user';
import { buildODataQuery } from '@/lib/utils';

export default function UserListingPage() {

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
        const queryString = buildODataQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
        });
        const data = await getUsers(queryString);
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status]);

  return (
    <UserTable
      data={data || []}
      totalItems={totalItem || 0}
      columns={columns}
    />
  );
}
