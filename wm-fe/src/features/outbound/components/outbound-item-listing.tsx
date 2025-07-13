'use client'

import { columns } from './outbound-item-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataOutboundOrderItemsQuery } from '@/lib/utils';
import { OutboundItemTable } from './outbound-item-tables';
import { getOutboundOrderItems } from '@/services/outboudOrder';
import { Button } from '@/components/ui/button';
import { NewOutboundItemModal } from '@/components/modal/new-outbound-item-modal';

export default function OutboundOrderItemListingPage({ outboundOrderId }: { outboundOrderId: string }) {
  const [totalItem, setTotalItem] = useState(0);
  const [data, setData] = useState<any[]>([]);
  // Showcasing the use of search params cache in nested RSCs
  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');
  const [openModal, setOpenModal] = useState(false);

  // Handler for confirming in modal
  const handleConfirm = () => {
    // TODO: Add logic for confirming new item
    setOpenModal(false);
  };

  // Handler for closing modal
  const handleClose = () => {
    setOpenModal(false);
  };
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
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status, outboundOrderId]);

  return (
    <>
      <div className='flex justify-end cursor-pointer'>
        <Button onClick={() => setOpenModal(true)}>Thêm mới</Button>
      </div>
      <NewOutboundItemModal
        isOpen={openModal}
        onClose={handleClose}
        onConfirm={handleConfirm}
        loading={false}
        id={outboundOrderId}
      />
      <OutboundItemTable
        data={data || []}
        totalItems={totalItem || 0}
        columns={columns}
      />
    </>
  );
}
