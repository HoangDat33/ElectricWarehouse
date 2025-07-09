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
import { ScrollArea } from '@/components/ui/scroll-area';
import { createUser, updateUser } from '@/services/user';
import { useRouter } from 'next/navigation';

export default function UserForm({
  initialData,
  id,
  pageTitle
}: {
  initialData: UserFormValues | null;
  id: string;
  pageTitle: string;
}) {
  const [zones, setZones] = useState<Zone[]>([])
  const [roles, setRoles] = useState<Role[]>([])
  const router = useRouter();
  const defaultUserValues = {
    id: initialData?.id || '',
    username: initialData?.username || '',
    email: initialData?.email || '',
    fullName: initialData?.fullName || '',
    phone: initialData?.phone || '',
    roleName: initialData?.roleName || '',
    roleId: roles.find(r => r.name === initialData?.roleName)?.id || '',
    status: initialData?.status !== undefined ? String(initialData.status) : '0',
    zone: initialData?.zone ? initialData.zone.map((z: any) => z.id) : [],
  };

  const form = useForm<z.infer<typeof userFormSchema>>({
    resolver: zodResolver(userFormSchema),
    values: defaultUserValues
  });

  // Reset form when initialData or roles change
  useEffect(() => {
    if (initialData && roles.length > 0) {
      form.reset({
        id: initialData?.id || '',
        username: initialData.username || '',
        email: initialData.email || '',
        fullName: initialData.fullName || '',
        phone: initialData.phone || '',
        roleName: initialData.roleName || '',
        roleId: roles.find(r => r.name === initialData?.roleName)?.id || '',
        status: initialData.status !== undefined ? String(initialData.status) : '0',
        zone: initialData.zone ? initialData.zone.map((z: any) => z.id) : [],
      });
    }
  }, [initialData, roles]);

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
      setRoles(dataRoles.data);
    }
    fetchData();
  }, [])

  async function onSubmit(values: UserFormValues) {
    try {
      if (initialData && initialData.id) {
        await updateUser(
          values.id ?? '',
          values.fullName ?? '',
          values.email ?? '',
          values.phone ?? '',
          values.roleId ?? '',
          values.status ?? '',
          values.zone ?? []
        );
      } else {
        await createUser(
          values.username,
          values.fullName ?? '',
          values.email ?? '',
          values.phone ?? '',
          values.roleId ?? '',
          values.status ?? '',
          values.zone ?? []
        );
      }
      toast.success(initialData ? 'Cập nhật thông tin thành công!' : 'Tạo người dùng thành công!');
      router.push('/dashboard/user');
    } catch (error: any) {
      toast.error(
        (error?.message && typeof error.message === 'string')
          ? error.message
          : (initialData && initialData.id ? 'Cập nhật thông tin thất bại!' : 'Tạo người dùng thất bại!')
      );
    }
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
                      <Input placeholder='Nhập tên đăng nhập' {...field} disabled={!!initialData} />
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
                        onValueChange={value => {
                          field.onChange(value); // set roleName
                          const selectedRole = roles.find(r => r.name === value);
                          form.setValue('roleId', selectedRole ? selectedRole.id : '');
                        }}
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
                        value={field.value}
                        onValueChange={field.onChange}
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
                      <ScrollArea className="flex flex-col gap-2 max-h-44 overflow-y-auto">
                        {zones.map((zone) => (
                          <label key={zone.id} className="flex items-center gap-2">
                            <Input
                              className='w-5 h-5'
                              type="checkbox"
                              value={zone.id}
                              checked={field.value?.includes(zone.id)}
                              onChange={e => {
                                if (e.target.checked) {
                                  field.onChange([...(field.value || []), zone.id]);
                                } else {
                                  field.onChange((field.value || []).filter((id: string) => id !== zone.id));
                                }
                              }}
                            />
                            {zone.name}
                          </label>
                        ))}
                      </ScrollArea>
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </div>

            <div className="flex flex-wrap gap-2 mb-2">
              {(form.watch('zone') ?? []).map((zoneId: string) => {
                const zoneObj = zones.find(z => z.id === zoneId);
                return zoneObj ? (
                  <span key={zoneId} className="px-2 py-1 bg-gray-200 rounded">
                    {zoneObj.name}
                  </span>
                ) : null;
              })}
            </div>

            <div className='flex justify-start gap-2'>
              <Button type='submit'>
                {isGuid(id) ? 'Cập nhật' : 'Thêm'}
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
