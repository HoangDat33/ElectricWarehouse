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

import { type InboundOrderFormValues, inboundOrderFormSchema } from '@/lib/validations';
import { toast } from 'sonner';
import { useEffect, useState } from 'react';
import { Supplier, User, Zone } from '@/models/models';
import { getSuppliers } from '@/services/supplier';
import { buildODataQuery } from '@/lib/utils';
import { Switch } from '@/components/ui/switch';
import { getUsers } from '@/services/user';
import { createInboundOrder, createInboundOrderFromFile, removeInboundOrder, updateInboundOrder } from '@/services/inboundOrder';
import { useRouter } from 'next/navigation';
import { getZones } from '@/services/zone';

export default function InboundOrderForm({
  initialData,
  id,
  pageTitle
}: {
  initialData: InboundOrderFormValues | null;
  id: string;
  pageTitle: string;
}) {
  const defaultValues = {
    supplierId: initialData?.supplierId || '',
    code: initialData?.code || '',
    productSerialNumber: initialData?.productSerialNumber || '',
    zoneId: initialData?.zoneId || '',
    quantity: initialData?.quantity || '',
    status: initialData?.status ?? 0,
    totalAmount: String(initialData?.totalAmount) ?? '',
    expectedDate: initialData?.expectedDate ? initialData.expectedDate.slice(0, 10) : '',
    receivedDate: initialData?.receivedDate ? initialData.receivedDate.slice(0, 10) : '',
    note: initialData?.note || '',
    createdById: initialData?.createdById || '',
    approvedById: initialData?.approvedById || '',
    file: undefined,
  };

  const form = useForm<z.infer<typeof inboundOrderFormSchema>>({
    resolver: zodResolver(inboundOrderFormSchema),
    values: defaultValues
  });

  const [suppliers, setSuppliers] = useState<Supplier[]>([]);
  const [users, setUsers] = useState<User[]>([]);
  const [zones, setZones] = useState<any[]>([]);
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
      const dataSupplier = await getSuppliers(queryString);
      const dataUser = await getUsers(queryString);
      const allData = await getZones();
      setSuppliers(dataSupplier);
      setUsers(dataUser)
      setZones(allData);
    };
    fetchData();
  }, []);

  useEffect(() => {
    form.reset(defaultValues);
  }, [initialData, suppliers, users]);

  // Remove đơn hàng
  const handleDelete = async () => {
    try {
      await removeInboundOrder(id);
      toast.success('Xóa đơn nhập hàng thành công');
      router.push('dashboard/inbound-order')
    } catch (error: any) {
      const message = typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';
      toast.error(message);
    }
  };

  async function onSubmit(values: InboundOrderFormValues) {
    try {
      if (id === "new") {
        if (!showFileInput) {
          await createInboundOrder({
            code: values.code,
            supplierId: values.supplierId,
            totalAmount: Number(values.totalAmount),
            expectedDate: Math.floor(new Date(values.expectedDate).getTime() / 1000),
            receivedDate: Math.floor(new Date(values.receivedDate).getTime() / 1000),
            note: values.note || '',
            status: Number(values.status),
            createdById: values.createdById,
            approvedById: values.approvedById,
            zoneId: values.zoneId,
            productSerialNumber: values.productSerialNumber,
            quantity: Number(values.quantity)
          });
        } else {
          await createInboundOrderFromFile({
            code: values.code,
            supplierId: values.supplierId,
            totalAmount: Number(values.totalAmount),
            expectedDate: Math.floor(new Date(values.expectedDate).getTime() / 1000),
            receivedDate: Math.floor(new Date(values.receivedDate).getTime() / 1000),
            note: values.note || '',
            status: Number(values.status),
            createdById: values.createdById,
            approvedById: values.approvedById,
            fileItem: values.file
          });
        }

        toast.success('Thêm mới đơn hàng thành công');
        router.push('/dashboard/inbound-order');
      } else {
        await updateInboundOrder({
          id: id,
          code: values.code,
          supplierId: values.supplierId,
          totalAmount: Number(values.totalAmount),
          expectedDate: Math.floor(new Date(values.expectedDate).getTime() / 1000),
          receivedDate: Math.floor(new Date(values.receivedDate).getTime() / 1000),
          note: values.note || '',
          status: Number(values.status),
          createdById: values.createdById,
          approvedById: values.approvedById,
        })
        toast.success('Cập nhật đơn hàng thành công');
        window.location.reload();
      }
    } catch (error: any) {
      const message = typeof error === 'string'
        ? error
        : error?.message || 'Có lỗi xảy ra';
      toast.error(message || 'Thêm mới sản phẩm thất bại');
    }
  }

  // Test
  const watchedFile = form.watch('file');

  useEffect(() => {
    if (watchedFile) {
      console.log('Watched file:', watchedFile);
      console.log('File name:', watchedFile.name);
      console.log('File size:', watchedFile.size);
    }
  }, [watchedFile]);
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
              Thêm danh sách nhập hàng từ file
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
                name='supplierId'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Nhà cung cấp</FormLabel>
                    <FormControl>
                      <Select value={field.value} onValueChange={field.onChange}>
                        <SelectTrigger className='w-full'>
                          <SelectValue placeholder='Chọn nhà cung cấp' />
                        </SelectTrigger>
                        <SelectContent>
                          {suppliers.map((supplier) => (
                            <SelectItem key={supplier.id} value={supplier.id}>
                              {supplier.name}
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
                name='code'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Mã phiếu nhập</FormLabel>
                    <FormControl>
                      <Input placeholder='Nhập mã phiếu nhập' {...field} />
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
                name='totalAmount'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Tổng tiền</FormLabel>
                    <FormControl>
                      <Input type='number' placeholder='Nhập tổng tiền' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name='expectedDate'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Ngày dự kiến</FormLabel>
                    <FormControl>
                      <Input type='date' placeholder='Chọn ngày dự kiến' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name='receivedDate'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Ngày nhận</FormLabel>
                    <FormControl>
                      <Input type='date' placeholder='Chọn ngày nhận' {...field} />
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
              <FormField
                control={form.control}
                name='createdById'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Người tạo đơn</FormLabel>
                    <FormControl>
                      <Select value={field.value} onValueChange={field.onChange}>
                        <SelectTrigger className='w-full'>
                          <SelectValue placeholder='Chọn người tạo đơn' />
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
                name='approvedById'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Người xác nhận</FormLabel>
                    <FormControl>
                      <Select value={field.value} onValueChange={field.onChange}>
                        <SelectTrigger className='w-full'>
                          <SelectValue placeholder='Chọn người xác nhận' />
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
              {!showFileInput && id === "new" && (
                <>
                  <FormField
                    control={form.control}
                    name='productSerialNumber'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Mã sản phẩm</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập mã sản phẩm' {...field} />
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
                    name='quantity'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Số lượng</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập số lượng' {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                </>
              )}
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
            <div className='flex justify-start gap-2'>
              <Button type='submit'>Lưu phiếu nhập</Button>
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
