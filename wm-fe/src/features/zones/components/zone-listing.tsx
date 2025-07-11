'use client'
import { ZoneTable } from './zone-tables';
import { createColumns } from './zone-tables/columns';
import { useEffect, useState } from 'react';
import { getZones } from '@/services/zone';
import { Zone } from '@/models/models';
import { Heading } from '@/components/ui/heading';
import { Separator } from '@/components/ui/separator';
import { Button } from '@/components/ui/button';
import { Plus } from 'lucide-react';
import Link from 'next/link';
import { parseAsInteger, useQueryState } from 'nuqs';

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
        const allData = await getZones();
        
        // Filter data based on search and status
        let filteredData = allData;
        
        // Apply search filter
        if (search) {
          filteredData = filteredData.filter((zone: Zone) => 
            zone.name.toLowerCase().includes(search.toLowerCase()) ||
            zone.description?.toLowerCase().includes(search.toLowerCase())
          );
        }
        
        // Apply status filter
        if (statusFilter) {
          filteredData = filteredData.filter((zone: Zone) => 
            zone.status.toString() === statusFilter
          );
        }
        
        // Calculate pagination
        const startIndex = (page - 1) * pageSize;
        const endIndex = startIndex + pageSize;
        const paginatedData = filteredData.slice(startIndex, endIndex);
        
        setData(paginatedData);
        setTotalItem(filteredData.length);
      } catch (err) {
        console.error("Error fetching zones", err);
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
