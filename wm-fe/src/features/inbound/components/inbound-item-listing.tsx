'use client'

import { columns } from './inbound-item-tables/columns';
import { useEffect, useState } from 'react';
import { useQueryState } from 'nuqs';
import { buildODataInboundOrderItemsQuery } from '@/lib/utils';
import { addNewInboundItem, createInboundOrderItemFromFile, getInboundOrderItems } from '@/services/inboundOrder';
import { InboundItemTable } from './inbound-item-tables';
import { Button } from '@/components/ui/button';
import { NewInboundItemModal } from '@/components/modal/new-inbound-item-modal';
import { InboundOrderItemFormValues } from '@/lib/validations';
import { toast } from 'sonner';

export default function InboundOrderItemListingPage({ inboundOrderId }: { inboundOrderId: string }) {
  const [totalItem, setTotalItem] = useState(0);
  const [data, setData] = useState<any[]>([]);
  // Showcasing the use of search params cache in nested RSCs
  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');
  const [showFileInput, setShowFileInput] = useState(false);
  const [openModal, setOpenModal] = useState(false);

  // Handler for confirming in modal
  const handleConfirm = async (values: InboundOrderItemFormValues) => {
    try {
      if (!showFileInput) {
        await addNewInboundItem({
          inboundOrderId: inboundOrderId,
          zoneId: values.zoneId,
          productSerialNumber: values.productSerialNumber || '',
          quantity: Number(values.quantity),
        });
      } else {
        await createInboundOrderItemFromFile({
          inboundOrderId: inboundOrderId,
          fileItem: values.file
        });
      }
      toast.success('Thêm mới thành phần đơn hàng thành công');
      setOpenModal(false);
      window.location.reload();
    } catch (error: any) {
      const message = typeof error === 'string'
        ? error
        : error?.message || 'Có lỗi xảy ra';
      toast.error(message || 'Thêm mới thành phần đơn hàng thất bại');
    }
  };

  // Handler for closing modal
  const handleClose = () => {
    setOpenModal(false);
  };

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
        setData(data);
      } catch (err) {
        console.error("Error fetching users", err);
      }
    };
    fetchUsers();
  }, [search, page, limit, status, inboundOrderId]);

  return (
    <>
      <div className='flex justify-end cursor-pointer'>
        <Button onClick={() => setOpenModal(true)}>Thêm mới</Button>
      </div>
      <NewInboundItemModal
        isOpen={openModal}
        onClose={handleClose}
        onConfirm={handleConfirm}
        loading={false}
        id={inboundOrderId}
        showFileInput={showFileInput}
        setShowFileInput={setShowFileInput}
      />
      <InboundItemTable
        data={data || []}
        totalItems={totalItem || 0}
        columns={columns}
      />
    </>
  );
}
