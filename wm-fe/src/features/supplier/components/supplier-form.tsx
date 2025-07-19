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

import { type SupplierFormValues, supplierFormSchema } from '@/lib/validations/supplier.schema';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';
import { isGuid } from '@/lib/utils';
// import { createSupplier, updateSupplier } from '@/services/supplier'; // Uncomment and implement these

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
        supplierCode: initialData?.supplierCode || '',
        taxCode: initialData?.taxCode || '',
        supplierType: initialData?.supplierType || '',
        isActive: initialData?.isActive ?? 1,
        note: initialData?.note || '',
    };

    const form = useForm<z.infer<typeof supplierFormSchema>>({
        resolver: zodResolver(supplierFormSchema),
        values: defaultSupplierValues
    });

    async function onSubmit(values: SupplierFormValues) {
        try {
            if (initialData && id) {
                // await updateSupplier(values); // Implement this
            } else {
                // await createSupplier(values); // Implement this
            }
            toast.success(initialData ? 'Cập nhật nhà cung cấp thành công!' : 'Tạo nhà cung cấp thành công!');
            router.push('/dashboard/supplier');
        } catch (error: any) {
            toast.error(
                (error?.message && typeof error.message === 'string')
                    ? error.message
                    : (initialData && id ? 'Cập nhật thất bại!' : 'Tạo thất bại!')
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
                                name='supplierCode'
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
                                name='supplierType'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Loại nhà cung cấp</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập loại nhà cung cấp' {...field} />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='isActive'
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
                                                    <SelectItem value='1'>Hoạt động</SelectItem>
                                                    <SelectItem value='0'>Ngừng hoạt động</SelectItem>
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
                            {isGuid(id) && (
                                <Button type='button' onClick={handleDelete}>Xóa</Button>
                            )}
                        </div>
                    </form>
                </Form>
            </CardContent>
        </Card>
    );
}
