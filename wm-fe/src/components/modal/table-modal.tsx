'use client';
import { useEffect, useState } from 'react';
import { Button } from '@/components/ui/button';
import { Modal } from '@/components/ui/modal';
import { CardContent, CardHeader, CardTitle } from '../ui/card';
import InboundOrderItemListingPage from '@/features/inbound/components/inbound-item-listing';

interface TableModalProps {
    isOpen: boolean;
    onClose: () => void;
    onConfirm: () => void;
    loading: boolean;
    id: string;
}

export const TableModal: React.FC<TableModalProps> = ({
    isOpen,
    onClose,
    onConfirm,
    loading,
    id,
}) => {
    const [isMounted, setIsMounted] = useState(false);

    useEffect(() => {
        setIsMounted(true);
    }, []);

    if (!isMounted) {
        return null;
    }

    return (
        <Modal
            title='Bạn có chắc chắn?'
            description='Hành động này không thể hoàn tác.'
            isOpen={isOpen}
            onClose={onClose}
        >
            <div className='flex w-full items-center justify-end space-x-2 pt-6'>
                <InboundOrderItemListingPage inboundOrderId={id} />
            </div>
        </Modal>
    );
};
