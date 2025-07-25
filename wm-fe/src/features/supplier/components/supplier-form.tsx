'use client';
import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import {
    Form,
    FormControl,
    FormField,
    FormItem,
    FormLabel,
    FormMessage
} from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue
} from '@/components/ui/select';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import * as z from 'zod';
import { useEffect } from 'react';

import { type SupplierFormValues, supplierFormSchema } from '@/lib/validations/supplier.schema';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';
import { createSupplier, updateSupplier } from '@/services/supplier';

export default function SupplierForm({
    initialData,
    id,
    pageTitle
}: {
    initialData: SupplierFormValues | null;
    id: string;
    pageTitle: string;
}) {
    const router = useRouter();
    const defaultSupplierValues = {
        name: initialData?.name || '',
        email: initialData?.email || '',
        phone: initialData?.phone || '',
        address: initialData?.address || '',
        contactPerson: initialData?.contactPerson || '',
        personCode: initialData?.personCode || '',
        taxCode: initialData?.taxCode || '',
        type: initialData?.type !== undefined ? String(initialData.type) : '', // luôn là string
        status: initialData?.status ?? 1,
        note: initialData?.note || '',
    };

    const form = useForm<z.infer<typeof supplierFormSchema>>({
        resolver: zodResolver(supplierFormSchema),
        values: defaultSupplierValues
    });

    useEffect(() => {
        form.reset(defaultSupplierValues);
    }, [initialData]);

    async function onSubmit(values: SupplierFormValues) {
        try {
            if (id === "new") {
                await createSupplier({
                    name: values.name,
                    email: values.email,
                    phone: values.phone,
                    address: values.address,
                    contactPerson: values.contactPerson,
                    personCode: values.personCode,
                    taxCode: values.taxCode,
                    supplierType: Number(values.type),
                    status: Number(values.status),
                    note: values.note || '',
                });
            } else {
                await updateSupplier({
                    id: id,
                    name: values.name,
                    email: values.email,
                    phone: values.phone,
                    address: values.address,
                    contactPerson: values.contactPerson,
                    personCode: values.personCode,
                    taxCode: values.taxCode,
                    supplierType: Number(values.type),
                    status: Number(values.status),
                    note: values.note || '',
                });
            }
            toast.success(initialData && id !== "new" ? 'Cập nhật nhà cung cấp thành công!' : 'Tạo nhà cung cấp thành công!');
            router.push('/dashboard/supplier');
        } catch (error: any) {
            toast.error(
                (error?.message && typeof error.message === 'string')
                    ? error.message
                    : (initialData && id !== "new" ? 'Cập nhật thất bại!' : 'Tạo thất bại!')
            );
        }
    }

    const handleDelete = async () => {
        try {
            toast.success('Xóa nhà cung cấp thành công');
        } catch (error: any) {
            const message = typeof error === 'string'
                ? error
                : error?.message || 'Có lỗi xảy ra';

            toast.error(message);
        }
    };

    const supplierTypeMap: Record<number, string> = {
        0: 'Nhà sản xuất',
        1: 'Nhà phân phối',
        2: 'Nhà bán buôn',
        3: 'Nhà bán lẻ',
        4: 'Nhà nhập khẩu',
        5: 'Nhà xuất khẩu',
        6: 'Nhà cung cấp dịch vụ',
    };

    return (
        <Card className='mx-auto w-full'>
            <CardHeader>
                <CardTitle className='text-left text-2xl font-bold'>
                    {pageTitle}
                </CardTitle>
            </CardHeader>
            <CardContent>
                <Form {...form}>
                    <form onSubmit={form.handleSubmit(onSubmit)} className='space-y-8'>
                        <div className='grid grid-cols-1 gap-6 md:grid-cols-2'>
                            <FormField
                                control={form.control}
                                name='name'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Tên nhà cung cấp</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập tên nhà cung cấp' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='email'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Email</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập email' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='phone'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Số điện thoại</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập số điện thoại' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='address'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Địa chỉ</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập địa chỉ' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='contactPerson'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Người liên hệ</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập người liên hệ' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='personCode'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Mã nhà cung cấp</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập mã nhà cung cấp' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='taxCode'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Mã số thuế</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập mã số thuế' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='type'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Loại nhà cung cấp</FormLabel>
                                        <FormControl>
                                            <Select
                                                value={field.value}
                                                onValueChange={field.onChange}
                                            >
                                                <SelectTrigger className='w-full'>
                                                    <SelectValue placeholder='Chọn loại nhà cung cấp' />
                                                </SelectTrigger>
                                                <SelectContent>
                                                    {Object.entries(supplierTypeMap).map(([value, label]) => (
                                                        <SelectItem key={value} value={value}>
                                                            {label}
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
                                name='status'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Trạng thái</FormLabel>
                                        <FormControl>
                                            <Select
                                                value={String(field.value)}
                                                onValueChange={val => field.onChange(Number(val))}
                                            >
                                                <SelectTrigger className='w-full'>
                                                    <SelectValue placeholder='Chọn trạng thái' />
                                                </SelectTrigger>
                                                <SelectContent>
                                                    <SelectItem value='0'>Hoạt động</SelectItem>
                                                    <SelectItem value='1'>Ngừng hoạt động</SelectItem>
                                                </SelectContent>
                                            </Select>
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />

                            <FormField
                                control={form.control}
                                name='note'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Ghi chú</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập ghi chú' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                        </div>
                        <div className='flex justify-start gap-2'>
                            <Button type='submit'>
                                {initialData && id ? 'Lưu thông tin' : 'Thêm'}
                            </Button>
                            {id !== "new" && (
                                <Button type='button' onClick={handleDelete}>Xóa</Button>
                            )}
                        </div>
                    </form>
                </Form>
            </CardContent>
        </Card>
    );
}
