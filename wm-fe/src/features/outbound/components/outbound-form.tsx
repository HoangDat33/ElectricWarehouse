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
import { Customer } from '@/models/models';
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
    totalAmount: initialData?.totalAmount ?? 0,
    shippingAddress: initialData?.shippingAddress || '',
    shippedDate: initialData?.shippedDate ? initialData.shippedDate.slice(0, 10) : '',
    note: initialData?.note || '',
    createdById: initialData?.createdById || '',
    approvedById: initialData?.approvedById || '',
  };

  const form = useForm<z.infer<typeof outboundOrderFormSchema>>({
    resolver: zodResolver(outboundOrderFormSchema),
    values: defaultValues
  });

  const [customers, setCustomers] = useState<Customer[]>([]);
  const [showFileInput, setShowFileInput] = useState(false);

  useEffect(() => {
    const fetchData = async () => {
    //   const data = await getCustomers();
    //   setCustomers(data);
    };
    fetchData();
  }, []);

  function onSubmit(values: OutboundOrderFormValues) {
    console.log('Update: ', values);
  }

  const handleDelete = async () => {
    try {
      toast.success('Xóa đơn xuất hàng thành công');
    } catch (error: any) {
      const message = typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';
      toast.error(message);
    }
  };

  return (
    <Card className='mx-auto w-full'>
      <CardHeader>
        <CardTitle className='text-left text-2xl font-bold'>{pageTitle}</CardTitle>
      </CardHeader>
      <CardContent>
        <Form {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className='space-y-8'>
            <div className="mb-4 flex items-center gap-2">
              <Switch
                checked={showFileInput}
                onCheckedChange={setShowFileInput}
                id="toggle-file-input"
              />
              <label htmlFor="toggle-file-input" className="cursor-pointer select-none">
                Thêm danh sách xuất hàng từ file
              </label>
            </div>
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
              {!showFileInput && id == null && (
                <>
                  <FormField
                    control={form.control}
                    name='productId'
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
                          <Input placeholder='Nhập mã khu vực' {...field} />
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
                  <FormField
                    control={form.control}
                    name='unitPrize'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Đơn giá</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập đơn giá' {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='batchNumber'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Số lô</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập số lô' {...field} />
                        </FormControl>
                        <FormMessage />
                      </FormItem>
                    )}
                  />
                  <FormField
                    control={form.control}
                    name='warrantyPeriod'
                    render={({ field }) => (
                      <FormItem>
                        <FormLabel>Ghi chú</FormLabel>
                        <FormControl>
                          <Input placeholder='Nhập hạn bảo hành' {...field} />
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
              {id && (
                <Button type='button' onClick={handleDelete}>Xóa</Button>
              )}
            </div>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
