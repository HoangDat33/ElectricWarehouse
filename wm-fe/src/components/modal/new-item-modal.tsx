'use client';
import { useEffect, useState } from 'react';
import { Button } from '@/components/ui/button';
import { Modal } from '@/components/ui/modal';

interface NewItemModalProps {
    isOpen: boolean;
    onClose: () => void;
    onConfirm: () => void;
    loading: boolean;
    id: string;
}

export const NewItemModal: React.FC<NewItemModalProps> = ({
    isOpen,
    onClose,
    onConfirm,
    loading,
    id,
}) => {

    return (
        <Modal
            title='Thêm mới'
            description='Thêm mới thành phần trong đơn hàng.'
            isOpen={isOpen}
            onClose={onClose}
        >
            <div className='flex w-full items-center justify-end space-x-2 pt-6'>
                <Button onClick={onClose}>Lưu</Button>
            </div>
        </Modal>
    );
};
