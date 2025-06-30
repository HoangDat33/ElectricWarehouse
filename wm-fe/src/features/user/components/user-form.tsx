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

import { type UserFormValues, userFormSchema } from '@/lib/validations';
import { toast } from 'sonner';
import { buildODataQuery, isGuid } from '@/lib/utils';
import { useEffect, useState } from 'react';
import { Role, Zone } from '@/models/models';
import { getZones } from '@/services/zone';
import { getRoles } from '@/services/role';

export default function UserForm({
  initialData,
  id,
  pageTitle
}: {
  initialData: UserFormValues | null;
  id: string;
  pageTitle: string;
}) {
  const defaultUserValues = {
    username: initialData?.username || '',
    email: initialData?.email || '',
    fullName: initialData?.fullName || '',
    phone: initialData?.phone || '',
    roleName: initialData?.roleName || '',
    status: initialData?.status ?? 0,
    zone: '',
  };
  
  const form = useForm<z.infer<typeof userFormSchema>>({
    resolver: zodResolver(userFormSchema),
    values: defaultUserValues
  });
  
  const [zones, setZones] = useState<Zone[]>([])
  const [roles, setRoles] = useState<Role[]>([])

  useEffect(() => {
    const fetchData = async () => {
      const queryString = buildODataQuery({
        page: '1',
        limit: '100',
        status: '',
        search: '',
      });
      const dataZones = await getZones(queryString);
      const dataRoles = await getRoles(queryString);
      setZones(dataZones);
      setRoles(dataRoles.data)
    }
    fetchData();
  },[])
  
  function onSubmit(values: UserFormValues) {
    console.log("Update: " , values)
  }

  const handleDelete = async () => {
    try {
      toast.success('Xóa danh mục sản phẩm thành công');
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
                name='username'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Tên đăng nhập</FormLabel>
                    <FormControl>
                      <Input placeholder='Nhập tên đăng nhập' {...field} />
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
                name='fullName'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Họ và tên</FormLabel>
                    <FormControl>
                      <Input placeholder='Nhập họ và tên' {...field} />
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
                name='roleName'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Vai trò</FormLabel>
                    <FormControl>
                      <Select
                        value={field.value}
                        onValueChange={field.onChange}
                      >
                        <SelectTrigger className='w-full'>
                          <SelectValue placeholder='Chọn vai trò' />
                        </SelectTrigger>
                        <SelectContent>
                          {roles.map((role) => (
                            <SelectItem key={role.id} value={role.name}>
                              {role.name}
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
                        value={String(field.value ?? 0)}
                        onValueChange={value => field.onChange(Number(value))}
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
                name='zone'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Kho (Zone)</FormLabel>
                    <FormControl>
                      <Select
                        value={field.value}
                        onValueChange={field.onChange}
                      >
                        <SelectTrigger className='w-full'>
                          <SelectValue placeholder='Chọn kho' />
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
            </div>

            <div className='flex justify-start gap-2'>
              <Button type='submit'>{isGuid(id) ? 'Cập nhật' : 'Thêm'}</Button>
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
