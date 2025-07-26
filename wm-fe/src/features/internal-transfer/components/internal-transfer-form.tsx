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

import { type InternalTransferFormValues, internalTransferFormSchema } from '@/lib/validations';
import { toast } from 'sonner';
import { useEffect, useState, useMemo } from 'react';
import { User, Zone, Product } from '@/models/models';
import { buildODataQuery } from '@/lib/utils';
import { getUsers } from '@/services/user';
import { getZones } from '@/services/zone';
import { useRouter } from 'next/navigation';
import { Switch } from '@/components/ui/switch';

export default function InternalTransferForm({
    initialData,
    id,
    pageTitle
}: {
    initialData: InternalTransferFormValues | null;
    id: string;
    pageTitle: string;
}) {
    const defaultValues = useMemo(() => ({
        id: initialData?.id || '',
        code: initialData?.code || '',
        status: initialData?.status ?? 0,
        transferDate: initialData?.transferDate ? new Date(initialData.transferDate) : new Date(),
        createdByID: initialData?.createdByID || '',
        approvedBy: initialData?.approvedBy || 'none',
        note: initialData?.note || '',
        productID: initialData?.productID || '',
        formZoneID: initialData?.formZoneID || '',
        toZoneID: initialData?.toZoneID || '',
        quantity: initialData?.quantity || 1,
        statusItem: initialData?.status || 1,
        itemNote: initialData?.itemNote || '',
        file: undefined,
    }), [initialData]);

    const form = useForm<z.infer<typeof internalTransferFormSchema>>({
        resolver: zodResolver(internalTransferFormSchema),
        values: defaultValues
    });

    const [users, setUsers] = useState<User[]>([]);
    const [zones, setZones] = useState<Zone[]>([]);
    const [showFileInput, setShowFileInput] = useState(false);
    const router = useRouter();

    // Lấy thông tin mẫu
    useEffect(() => {
        const fetchData = async () => {
            const queryString = buildODataQuery({
                page: '1',
                limit: '100',
                status: '',
                search: '',
            });
            const dataUser = await getUsers(queryString);
            const allZones = await getZones();
            setUsers(dataUser);
            setZones(allZones);
        };
        fetchData();
    }, []);

    useEffect(() => {
        form.reset(defaultValues);
    }, [defaultValues]);

    // Remove phiếu chuyển
    const handleDelete = async () => {
        try {
            // await removeInternalTransfer(id);
            toast.success('Xóa phiếu chuyển thành công');
            router.push('/dashboard/internal-transfer');
        } catch (error: any) {
            const message = typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';
            toast.error(message);
        }
    };

    async function onSubmit(values: InternalTransferFormValues) {
        try {
            if (id === "new") {
                // await createInternalTransfer({
                //   code: values.code,
                //   status: Number(values.status),
                //   transferDate: Math.floor(values.transferDate.getTime() / 1000),
                //   note: values.note || '',
                //   createdByID: values.createdByID,
                //   approvedBy: values.approvedBy === 'none' ? null : values.approvedBy,
                //   productID: values.productID,
                //   formZoneID: values.formZoneID,
                //   toZoneID: values.toZoneID,
                //   quantity: Number(values.quantity),
                //   itemNote: values.itemNote || '',
                // });

                toast.success('Thêm mới phiếu chuyển thành công');
                router.push('/dashboard/internal-transfer');
            } else {
                // await updateInternalTransfer({
                //   id: id,
                //   code: values.code,
                //   status: Number(values.status),
                //   transferDate: Math.floor(values.transferDate.getTime() / 1000),
                //   note: values.note || '',
                //   createdByID: values.createdByID,
                //   approvedBy: values.approvedBy === 'none' ? null : values.approvedBy,
                //   productID: values.productID,
                //   formZoneID: values.formZoneID,
                //   toZoneID: values.toZoneID,
                //   quantity: Number(values.quantity),
                //   itemNote: values.itemNote || '',
                // });
                toast.success('Cập nhật phiếu chuyển thành công');
                window.location.reload();
            }
        } catch (error: any) {
            const message = typeof error === 'string'
                ? error
                : error?.message || 'Có lỗi xảy ra';
            toast.error(message || 'Thêm mới phiếu chuyển thất bại');
        }
    }

    return (
        <Card className='mx-auto w-full'>
            <CardHeader>
                <CardTitle className='text-left text-2xl font-bold'>{pageTitle}</CardTitle>
                {
                    id === "new" &&
                    <div className="mb-4 flex items-center gap-2">
                        <Switch
                            checked={showFileInput}
                            onCheckedChange={setShowFileInput}
                            id="toggle-file-input"
                        />
                        <label htmlFor="toggle-file-input" className="cursor-pointer select-none">
                            Thêm danh sách vận chuyển từ file
                        </label>
                    </div>
                }
            </CardHeader>
            <CardContent>
                <Form {...form}>
                    <form onSubmit={form.handleSubmit(onSubmit)} className='space-y-8'>
                        <div className='grid grid-cols-1 gap-6 md:grid-cols-2'>
                            <FormField
                                control={form.control}
                                name='code'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Mã phiếu chuyển</FormLabel>
                                        <FormControl>
                                            <Input placeholder='Nhập mã phiếu chuyển' {...field} />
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
                                            <Select value={String(field.value ?? 0)} onValueChange={value => field.onChange(Number(value))}>
                                                <SelectTrigger className='w-full'>
                                                    <SelectValue placeholder='Chọn trạng thái' />
                                                </SelectTrigger>
                                                <SelectContent>
                                                    <SelectItem value='0'>Chờ duyệt</SelectItem>
                                                    <SelectItem value='1'>Đã duyệt</SelectItem>
                                                    <SelectItem value='2'>Đã nhận</SelectItem>
                                                </SelectContent>
                                            </Select>
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            <FormField
                                control={form.control}
                                name='transferDate'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Ngày chuyển</FormLabel>
                                        <FormControl>
                                            <Input
                                                type='date'
                                                placeholder='Chọn ngày chuyển'
                                                value={field.value ? field.value.toISOString().split('T')[0] : ''}
                                                onChange={(e) => field.onChange(new Date(e.target.value))}
                                            />
                                        </FormControl>
                                        <FormMessage />
                                    </FormItem>
                                )}
                            />
                            {!showFileInput && id === "new" && (
                                <>
                                    <FormField
                                        control={form.control}
                                        name='productID'
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Sản phẩm</FormLabel>
                                                <FormControl>
                                                    <Input placeholder='Nhập serial number' {...field} />
                                                </FormControl>
                                                <FormMessage />
                                            </FormItem>
                                        )}
                                    />
                                    <FormField
                                        control={form.control}
                                        name='formZoneID'
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Kho xuất</FormLabel>
                                                <FormControl>
                                                    <Select value={field.value} onValueChange={field.onChange}>
                                                        <SelectTrigger className='w-full'>
                                                            <SelectValue placeholder='Chọn kho xuất' />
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
                                        name='toZoneID'
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Kho nhập</FormLabel>
                                                <FormControl>
                                                    <Select value={field.value} onValueChange={field.onChange}>
                                                        <SelectTrigger className='w-full'>
                                                            <SelectValue placeholder='Chọn kho nhập' />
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
                                        name='quantity'
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Số lượng</FormLabel>
                                                <FormControl>
                                                    <Input
                                                        type='number'
                                                        placeholder='Nhập số lượng'
                                                        value={field.value}
                                                        onChange={(e) => field.onChange(Number(e.target.value))}
                                                    />
                                                </FormControl>
                                                <FormMessage />
                                            </FormItem>
                                        )}
                                    />
                                </>
                            )}
                            <FormField
                                control={form.control}
                                name='createdByID'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Người tạo</FormLabel>
                                        <FormControl>
                                            <Select value={field.value} onValueChange={field.onChange}>
                                                <SelectTrigger className='w-full'>
                                                    <SelectValue placeholder='Chọn người tạo' />
                                                </SelectTrigger>
                                                <SelectContent>
                                                    {users.map((user) => (
                                                        <SelectItem key={user.id} value={user.id}>
                                                            {user.fullName}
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
                                name='approvedBy'
                                render={({ field }) => (
                                    <FormItem>
                                        <FormLabel>Người duyệt</FormLabel>
                                        <FormControl>
                                            <Select value={field.value || 'none'} onValueChange={field.onChange}>
                                                <SelectTrigger className='w-full'>
                                                    <SelectValue placeholder='Chọn người duyệt' />
                                                </SelectTrigger>
                                                <SelectContent>
                                                    <SelectItem value="none">Chưa duyệt</SelectItem>
                                                    {users.map((user) => (
                                                        <SelectItem key={user.id} value={user.id}>
                                                            {user.fullName}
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
                            {!showFileInput && id === "new" && (
                                <>
                                    <FormField
                                        control={form.control}
                                        name='itemNote'
                                        render={({ field }) => (
                                            <FormItem>
                                                <FormLabel>Ghi chú sản phẩm</FormLabel>
                                                <FormControl>
                                                    <Input placeholder='Nhập ghi chú sản phẩm' {...field} />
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
                                                <FormLabel>Trạng thái sản phẩm</FormLabel>
                                                <FormControl>
                                                    <Select value={String(field.value ?? 0)} onValueChange={value => field.onChange(Number(value))}>
                                                        <SelectTrigger className='w-full'>
                                                            <SelectValue placeholder='Chọn trạng thái' />
                                                        </SelectTrigger>
                                                        <SelectContent>
                                                            <SelectItem value='0'>Chờ duyệt</SelectItem>
                                                            <SelectItem value='1'>Đã duyệt</SelectItem>
                                                            <SelectItem value='2'>Đã nhận</SelectItem>
                                                        </SelectContent>
                                                    </Select>
                                                </FormControl>
                                                <FormMessage />
                                            </FormItem>
                                        )}
                                    />
                                </>
                            )}
                            {showFileInput && id === "new" && (
                                <FormField
                                    control={form.control}
                                    name="file"
                                    render={({ field }) => (
                                        <FormItem>
                                            <FormLabel>File danh sách vận chuyển</FormLabel>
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
                        <div className='flex justify-start gap-2'>
                            <Button type='submit'>Lưu phiếu chuyển</Button>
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
