'use client'
import { ZoneTable } from './zone-tables';
import { createColumns } from './zone-tables/columns';
import { useEffect, useState } from 'react';
import { getZones, getZonesOData } from '@/services/zone';
import { Zone } from '@/models/models';
import { Heading } from '@/components/ui/heading';
import { Separator } from '@/components/ui/separator';
import { Button } from '@/components/ui/button';
import { Plus } from 'lucide-react';
import Link from 'next/link';
import { parseAsInteger, useQueryState } from 'nuqs';

// OData query builder utility for zone filtering
interface ZoneFilterOptions {
  search?: string;
  status?: number;
  page?: number;
  pageSize?: number;
}

const buildZoneODataQuery = (options: ZoneFilterOptions): string => {
  const queryParts: string[] = [];
  const filterParts: string[] = [];

  // Search filter
  if (options.search && options.search.trim()) {
    const searchTerm = options.search.toLowerCase();
    filterParts.push(`(contains(tolower(name), '${searchTerm}') or contains(tolower(description), '${searchTerm}'))`);
  }

  // Status filter
  if (options.status !== undefined) {
    filterParts.push(`status eq ${options.status}`);
  }

  // Add filter to query if any filters exist
  if (filterParts.length > 0) {
    queryParts.push(`$filter=${filterParts.join(' and ')}`);
  }

  // Default sorting by name
  queryParts.push(`$orderby=name asc`);

  // Pagination
  if (options.page !== undefined && options.pageSize !== undefined) {
    const skip = (options.page - 1) * options.pageSize;
    queryParts.push(`$skip=${skip}`);
    queryParts.push(`$top=${options.pageSize}`);
  }

  // Add count for pagination
  queryParts.push('$count=true');

  return queryParts.join('&');
};

export default function ZoneListingPage() {
  const [totalItem, setTotalItem] = useState(0);
  const [data, setData] = useState<Zone[]>([]);
  const [refreshKey, setRefreshKey] = useState(0);
  const [page] = useQueryState('page', parseAsInteger.withDefault(1));
  const [pageSize] = useQueryState('perPage', parseAsInteger.withDefault(10));
  const [search, setSearch] = useQueryState('q', { defaultValue: '' });
  const [statusFilter, setStatusFilter] = useQueryState('status', { defaultValue: '' });

  // Function to trigger refresh
  const refreshData = () => {
    setRefreshKey(prev => prev + 1);
  };

  useEffect(() => {
    const fetchZones = async () => {
      try {
        // Build OData query
        const odataQuery = buildZoneODataQuery({
          search: search || undefined,
          status: statusFilter ? parseInt(statusFilter) : undefined,
          page,
          pageSize
        });

        console.log('OData Query:', odataQuery);
        const response = await getZonesOData(odataQuery);
        
        // Handle OData response format
        if (response && Array.isArray(response.value)) {
          // OData response with count
          setData(response.value);
          setTotalItem(response['@odata.count'] || response.value.length);
        } else if (Array.isArray(response)) {
          // Regular array response (fallback)
          setData(response);
          setTotalItem(response.length);
        } else {
          setData([]);
          setTotalItem(0);
        }
      } catch (err) {
        console.error("Error fetching zones", err);
        setData([]);
        setTotalItem(0);
      }
    };
    fetchZones();
  }, [refreshKey, page, pageSize, search, statusFilter]);

  const columns = createColumns(refreshData);

  return (
    <div className='flex flex-1 flex-col space-y-4'>
      <div className='flex items-start justify-between'>
        <Heading
          title='Quản lý khu vực'
          description='Quản lý các khu vực trong kho'
        />
        <div className="flex gap-2">
          <Button asChild>
            <Link href="/dashboard/zone/new">
              <Plus className="mr-2 h-4 w-4" />
              Thêm khu vực
            </Link>
          </Button>
        </div>
      </div>
      <Separator />
      <ZoneTable
        data={data || []}
        totalItems={totalItem || 0}
        columns={columns}
        onRefresh={refreshData}
      />
    </div>
  );
}
