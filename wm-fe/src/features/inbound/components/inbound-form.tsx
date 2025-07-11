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
import { Supplier } from '@/models/models';
import { getSuppliers } from '@/services/supplier';
import { buildODataQuery } from '@/lib/utils';
import { Switch } from '@/components/ui/switch';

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
    status: initialData?.status ?? 0,
    totalAmount: initialData?.totalAmount ?? '',
    expectedDate: initialData?.expectedDate ? initialData.expectedDate.slice(0, 10) : '',
    receivedDate: initialData?.receivedDate ? initialData.receivedDate.slice(0, 10) : '',
    note: initialData?.note || '',
    createdById: initialData?.createdById || '',
    approvedById: initialData?.approvedById || 'Chưa có',
  };

  const form = useForm<z.infer<typeof inboundOrderFormSchema>>({
    resolver: zodResolver(inboundOrderFormSchema),
    values: defaultValues
  });

  const [suppliers, setSuppliers] = useState<Supplier[]>([]);
  const [showFileInput, setShowFileInput] = useState(false);

  useEffect(() => {
    const fetchData = async () => {
      // Lấy danh sách nhà cung cấp
      const queryString = buildODataQuery({
        page: '1',
        limit: '100',
        status: '',
        search: '',
      });
      const data = await getSuppliers(queryString);
      setSuppliers(data);
    };
    fetchData();
  }, []);
  const watchedFile = form.watch('file');

  useEffect(() => {
    if (watchedFile) {
      console.log('Watched file:', watchedFile);
      console.log('File name:', watchedFile.name);
      console.log('File size:', watchedFile.size);
    }
  }, [watchedFile]);

  function onSubmit(values: InboundOrderFormValues) {
    console.log('Update: ', values);
  }

  const handleDelete = async () => {
    try {
      toast.success('Xóa đơn nhập hàng thành công');
    } catch (error: any) {
      const message = typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';
      toast.error(message);
    }
  };

  return (
    <Card className='mx-auto w-full'>
      <CardHeader>
        <CardTitle className='text-left text-2xl font-bold'>{pageTitle}</CardTitle>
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
                      <Input placeholder='Nhập người tạo đơn' {...field} disabled/>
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
                      <Input placeholder='Nhập ghi chú' {...field} disabled/>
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
