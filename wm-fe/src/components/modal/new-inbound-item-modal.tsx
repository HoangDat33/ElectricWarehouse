'use client';

import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { inboundOrderItemFormSchema, InboundOrderItemFormValues } from '@/lib/validations/inboundOrder.schema';

import { Button } from '@/components/ui/button';
import { Modal } from '@/components/ui/modal';
import { Input } from '@/components/ui/input';
import {
    Form,
    FormField,
    FormItem,
    FormLabel,
    FormControl,
    FormMessage
} from '@/components/ui/form';

interface NewInboundItemModalProps {
    isOpen: boolean;
    onClose: () => void;
    onConfirm: (data: InboundOrderItemFormValues) => void;
    loading: boolean;
    id: string;
}

export const NewInboundItemModal: React.FC<NewInboundItemModalProps> = ({
    isOpen,
    onClose,
    onConfirm,
    loading,
    id,
}) => {
    const form = useForm<InboundOrderItemFormValues>({
        resolver: zodResolver(inboundOrderItemFormSchema),
        defaultValues: {
            inboundOrderId: id,
            productId: '',
            zoneId: '',
            quantity: '',
            unitPrize: '',
            batchNumber: '',
            warrantyPeriod: '',
        },
    });

    const handleSubmit = (values: InboundOrderItemFormValues) => {
        onConfirm(values);
    };

    return (
        <Modal
            title="Thêm mới"
            description="Thêm mới thành phần trong đơn hàng."
            isOpen={isOpen}
            onClose={onClose}
        >
            <Form {...form}>
                <form
                    onSubmit={form.handleSubmit(handleSubmit)}
                    className="relative pb-20" // tạo khoảng trống cho nút bên dưới
                >
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                        <FormField
                            control={form.control}
                            name="productId"
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Sản phẩm</FormLabel>
                                    <FormControl>
                                        <Input placeholder="Nhập mã sản phẩm" {...field} />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        <FormField
                            control={form.control}
                            name="zoneId"
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Khu vực</FormLabel>
                                    <FormControl>
                                        <Input placeholder="Nhập mã khu vực" {...field} />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        <FormField
                            control={form.control}
                            name="quantity"
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Số lượng</FormLabel>
                                    <FormControl>
                                        <Input placeholder="Nhập số lượng" {...field} />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        <FormField
                            control={form.control}
                            name="unitPrize"
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Đơn giá</FormLabel>
                                    <FormControl>
                                        <Input placeholder="Nhập đơn giá" {...field} />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        <FormField
                            control={form.control}
                            name="batchNumber"
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Số lô</FormLabel>
                                    <FormControl>
                                        <Input placeholder="Nhập số lô" {...field} />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                        <FormField
                            control={form.control}
                            name="warrantyPeriod"
                            render={({ field }) => (
                                <FormItem>
                                    <FormLabel>Hạn bảo hành</FormLabel>
                                    <FormControl>
                                        <Input type='date' placeholder='Chọn hạn bảo hành' {...field} />
                                    </FormControl>
                                    <FormMessage />
                                </FormItem>
                            )}
                        />
                    </div>

                    {/* Button cố định góc phải dưới modal */}
                    <div className="fixed bottom-6 right-6 flex gap-2">
                        <Button
                            type="button"
                            variant="outline"
                            onClick={onClose}
                            disabled={loading}
                        >
                            Hủy
                        </Button>
                        <Button type="submit" disabled={loading}>
                            Lưu
                        </Button>
                    </div>
                </form>
            </Form>
        </Modal>
    );
};
