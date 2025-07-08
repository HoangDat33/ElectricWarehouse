'use client';
import { toast } from 'sonner';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import { type UserFormValues, userFormSchema } from '@/lib/validations';
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage
} from '@/components/ui/form';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { Input } from '@/components/ui/input';
import * as z from 'zod';
import { Button } from '@/components/ui/button';
import { useEffect, useState } from 'react';
import { getUser, updateProfile } from '@/services/user';
import { Zone } from '@/models/models';
import { getZones } from '@/services/zone';

export default function ProfileViewPage() {
  const defaultValues: UserFormValues = {
    username: '',
    email: '',
    fullName: '',
    phone: '',
    roleName: '',
    status: '',
    zone: [],
  };

  const form = useForm<UserFormValues>({
    resolver: zodResolver(userFormSchema),
    defaultValues,
  });

  const [zones, setZones] = useState<Zone[]>([]);

  useEffect(() => {
    const userInfo = localStorage.getItem("user");
    if (userInfo) {
      try {
        const user = JSON.parse(userInfo);
        const fetchData = async () => {
          const data = await getUser(user.id);
          if (data && data.success && data.data) {
            form.reset({
              ...data.data,
              status: data.status,
              zone: Array.isArray(data.data.zone) ? data.data.zone.map((z: any) => z.id) : [], // lưu mảng id
            });
          }
        };
        const fetchZones = async () => {
          const resp = await getZones(user.id);
          setZones(resp); // resp.data là mảng zone
        };
        fetchData();
        fetchZones();
      } catch (error) {
        toast.warning("Lấy thông tin thất bại");
      }
    }
  }, [form]);

  async function onSubmit(values: UserFormValues): Promise<void> {
    try {
      await updateProfile(values.fullName ?? '', values.email ?? '', values.phone ?? '');
      toast.success('Cập nhật thông tin thành công!');
    } catch (error: any) {
      toast.warning('Cập nhật thông tin thất bại!');
    }
  }

  const zoneIds = form.watch('zone') ?? [];

  return (
    <Card className="w-full">
      <CardHeader>
        <CardTitle className="text-left text-2xl font-bold">Thông tin cá nhân</CardTitle>
      </CardHeader>
      <CardContent>
        <Form {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-6">
            <div className="grid grid-cols-1 gap-6 md:grid-cols-2">
              <FormField
                control={form.control}
                name="fullName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Họ tên</FormLabel>
                    <FormControl>
                      <Input {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="email"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Email</FormLabel>
                    <FormControl>
                      <Input type="email" {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="phone"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Số điện thoại</FormLabel>
                    <FormControl>
                      <Input {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="username"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Tên đăng nhập</FormLabel>
                    <FormControl>
                      <Input {...field} disabled />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="roleName"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Vai trò</FormLabel>
                    <FormControl>
                      <Input disabled {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name="status"
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Trạng thái</FormLabel>
                    <FormControl>
                      <Input
                        disabled
                        value={
                          String(field.value) === '0'
                            ? 'Hoạt động'
                            : 'Không hoạt động'
                        }
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </div>
            {/* Hiển thị các zone */}
            <div>
              <FormLabel>Khu vực (Zone)</FormLabel>
              <div className="flex flex-wrap gap-2 mt-2">
                {zoneIds.length === 0 && <span>Không có khu vực nào</span>}
                {zoneIds.map((zid: string) => {
                  const zoneObj = zones.find(z => z.id === zid);
                  return (
                    <span key={zid} className="bg-gray-200 px-2 py-1 rounded">
                      {zoneObj ? zoneObj.name : zid}
                    </span>
                  );
                })}
              </div>
            </div>
            <div className="flex justify-start">
              <Button type="submit" className="btn btn-primary" variant="default">
                Cập nhật
              </Button>
            </div>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
