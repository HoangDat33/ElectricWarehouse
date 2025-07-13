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
import { Switch } from '@/components/ui/switch';

import { type OutboundOrderFormValues, outboundOrderFormSchema } from '@/lib/validations/outboundOrder.schema';
import { toast } from 'sonner';
import { useEffect, useState } from 'react';
import { Customer, User } from '@/models/models';
import { getCustomers } from '@/services/customer';
import { buildODataQuery } from '@/lib/utils';
import { getUsers } from '@/services/user';
import { getZones } from '@/services/zone';
import { useRouter } from 'next/navigation';
import { createOutboundOrder, createOutboundOrderFromFile, removeOutboundOrder, updateOutboundOrder } from '@/services/outboudOrder';
//import { getCustomers } from '@/services/customer';

export default function OutboundOrderForm({
  initialData,
  id,
  pageTitle
}: {
  initialData: OutboundOrderFormValues | null;
  id: string;
  pageTitle: string;
}) {
  const defaultValues = {
    customerId: initialData?.customerId || '',
    code: initialData?.code || '',
    status: initialData?.status ?? 0,
    totalAmount: String(initialData?.totalAmount) ?? 0,
    shippingAddress: initialData?.shippingAddress || '',
    shippedDate: initialData?.shippedDate ? initialData.shippedDate.slice(0, 10) : '',
    note: initialData?.note || '',
    createdById: initialData?.createdById || '',
    approvedById: initialData?.approvedById || '',
    file: undefined,
    productSerialNumber: initialData?.productSerialNumber || '',
    zoneId: initialData?.zoneId || '',
    quantity: initialData?.quantity || '',
  };

  const form = useForm<z.infer<typeof outboundOrderFormSchema>>({
    resolver: zodResolver(outboundOrderFormSchema),
    values: defaultValues
  });

  const [customers, setCustomers] = useState<Customer[]>([]);
  const [showFileInput, setShowFileInput] = useState(false);
  const [users, setUsers] = useState<User[]>([]);
  const [zones, setZones] = useState<any[]>([]);
  const router = useRouter();

  useEffect(() => {
    const fetchData = async () => {
      const queryString = buildODataQuery({
        page: '1',
        limit: '100',
        status: '',
        search: '',
      });
      const data = await getCustomers(queryString);
      const dataUser = await getUsers(queryString);
      const allData = await getZones();
      setCustomers(data);
      setUsers(dataUser)
      setZones(allData);
    };
    fetchData();
  }, []);

  useEffect(() => {
    form.reset(defaultValues);
  }, [initialData, customers, users]);

  async function onSubmit(values: OutboundOrderFormValues) {
    try {
      if (id === "new") {
        if (!showFileInput) {
          await createOutboundOrder({
            code: values.code,
            customerId: values.customerId,
            totalAmount: Number(values.totalAmount),
            shippingAddress: values.shippingAddress || '',
            shippedDate: Math.floor(new Date(values.shippedDate).getTime() / 1000),
            note: values.note || '',
            status: Number(values.status),
            createdById: values.createdById,
            approvedById: values.approvedById,
            zoneId: values.zoneId,
            productSerialNumber: values.productSerialNumber,
            quantity: Number(values.quantity)
          });
        } else {
          await createOutboundOrderFromFile({
            code: values.code,
            customerId: values.customerId,
            totalAmount: Number(values.totalAmount),
            shippingAddress: values.shippingAddress || '',
            shippedDate: Math.floor(new Date(values.shippedDate).getTime() / 1000),
            note: values.note || '',
            status: Number(values.status),
            createdById: values.createdById,
            approvedById: values.approvedById,
            fileItem: values.file
          });
        }

        toast.success('Thêm mới đơn hàng thành công');
        router.push('/dashboard/outbound-order');
      } else {
        await updateOutboundOrder({
          id: id,
          code: values.code,
          customerId: values.customerId,
          totalAmount: Number(values.totalAmount),
          shippingAddress: values.shippingAddress || '',
          shippedDate: Math.floor(new Date(values.shippedDate).getTime() / 1000),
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

  // Remove đơn hàng
  const handleDelete = async () => {
    try {
      await removeOutboundOrder(id);
      toast.success('Xóa đơn xuất hàng thành công');
      router.push('dashboard/outbound-order')
    } catch (error: any) {
      const message = typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';
      toast.error(message);
    }
  };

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
                name='customerId'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Khách hàng</FormLabel>
                    <FormControl>
                      <Select value={field.value} onValueChange={field.onChange}>
                        <SelectTrigger className='w-full'>
                          <SelectValue placeholder='Chọn khách hàng' />
                        </SelectTrigger>
                        <SelectContent>
                          {customers.map((customer) => (
                            <SelectItem key={customer.id} value={customer.id}>
                              {customer.name}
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
                    <FormLabel>Mã phiếu xuất</FormLabel>
                    <FormControl>
                      <Input className='w-full' placeholder='Nhập mã phiếu xuất' {...field} />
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
                          <SelectItem value='2'>Đã giao</SelectItem>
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
                      <Input className='w-full' type='number' placeholder='Nhập tổng tiền' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name='shippingAddress'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Địa chỉ giao hàng</FormLabel>
                    <FormControl>
                      <Input className='w-full' placeholder='Nhập địa chỉ giao hàng' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name='shippedDate'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Ngày giao</FormLabel>
                    <FormControl>
                      <Input className='w-full' type='date' placeholder='Chọn ngày giao' {...field} />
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
                      <Input className='w-full' placeholder='Nhập ghi chú' {...field} />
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
                        <FormLabel>Sản phẩm</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập seri sản phẩm' {...field} />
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
                      <FormLabel>File danh sách sản phẩm xuất kho</FormLabel>
                      <FormControl>
                        <Input
                          type="file"
                          onChange={e => field.onChange(e.target.files?.[0])}
                        />
                      </FormControl>
                      <FormMessage />
                    </FormItem>
                  )}
                />
              )}
            </div>
            <div className='flex justify-start gap-2'>
              <Button type='submit'>Lưu phiếu xuất</Button>
              {id !== "new"  && (
                <Button type='button' onClick={handleDelete}>Xóa</Button>
              )}
            </div>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
