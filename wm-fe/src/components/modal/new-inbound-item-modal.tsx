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
import { useEffect, useState } from 'react';
import { getZones } from '@/services/zone';
import { Select, SelectTrigger, SelectContent, SelectItem, SelectValue } from '../ui/select';
import { Switch } from '../ui/switch';

interface NewInboundItemModalProps {
    isOpen: boolean;
    onClose: () => void;
    onConfirm: (data: InboundOrderItemFormValues) => void;
    loading: boolean;
    id: string;
    showFileInput: boolean;
    setShowFileInput: (value: boolean) => void;
}

export const NewInboundItemModal: React.FC<NewInboundItemModalProps> = ({
    isOpen,
    onClose,
    onConfirm,
    loading,
    id,
    showFileInput,
    setShowFileInput
}) => {
    const form = useForm<InboundOrderItemFormValues>({
        resolver: zodResolver(inboundOrderItemFormSchema),
        defaultValues: {
            inboundOrderId: id,
            productSerialNumber: '',
            zoneId: '',
            quantity: '',
        },
    });

    const [zones, setZones] = useState<any[]>([]);
    useEffect(() => {
        const fetchData = async () => {
            const allData = await getZones();
            setZones(allData);
        };
        fetchData();
    }, []);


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
            <div className="mb-4 flex items-center gap-2">
                <Switch
                    checked={showFileInput}
                    onCheckedChange={setShowFileInput}
                    id="toggle-file-input"
                />
                <label htmlFor="toggle-file-input" className="cursor-pointer select-none">
                    Thêm danh sách nhập hàng từ file
                </label>
            </div>
            <Form {...form}>
                <form
                    onSubmit={form.handleSubmit(handleSubmit)}
                    className="relative pb-20" // tạo khoảng trống cho nút bên dưới
                >
                    <div className={`grid ${showFileInput ? 'grid-cols-1' : 'grid-cols-2'} gap-4`}>
                        {
                            !showFileInput &&
                            <>
                                <FormField
                                    control={form.control}
                                    name="productSerialNumber"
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
                                    name='zoneId'
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>Khu vực</FormLabel>
                                            <FormControl>
                                                <Select value={field.value} onValueChange={field.onChange}>
                                                    <SelectTrigger className='w-full'>
                                                        <SelectValue placeholder='Chọn khu vực' />
                                                    </SelectTrigger>
                                                    <SelectContent>
                                                        {zones.map((zone) => (
                                                            <SelectItem key={zone.id} value={zone.id}>
                                                                {zone.name}
                                                            </SelectItem>
                                                        ))}
                                                    </SelectContent>
                                                </Select>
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
                            </>
                        }
                        {showFileInput && (
                            <FormField
                                control={form.control}
                                name="file"
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>File danh sách sản phẩm nhập kho</FormLabel>
                                        <FormControl>
                                            <Input
                                                type="file"
                                                onChange={e => {
                                                    const file = e.target.files?.[0];
                                                    field.onChange(file);
                                                }}
                                            />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                        )}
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
