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
import { Textarea } from '@/components/ui/textarea';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import * as z from 'zod';
import { CreateZoneDto, Zone } from '@/models/models';
import { ZoneStatus } from '@/constants/status';
import { toast } from 'sonner';
import { useEffect } from 'react';
import { createZone, getZoneById, updateZone } from '@/services/zone';
import { useRouter } from 'next/navigation';

// Create schema for zone form validation
const zoneFormSchema = z.object({
  name: z.string().min(1, "Tên không được để trống"),
  description: z.string().optional(),
  capacity: z.coerce.number().min(0, "Dung lượng phải lớn hơn hoặc bằng 0"),
  status: z.coerce.number().min(0).max(2),
});

type ZoneFormValues = z.infer<typeof zoneFormSchema>;

export default function ZoneForm({
  initialData,
  id,
  pageTitle
}: {
  initialData: Zone | null;
  id: string;
  pageTitle: string;
}) {
  const router = useRouter();

  const defaultValues: ZoneFormValues = {
    name: initialData?.name || '',
    description: initialData?.description || '',
    capacity: initialData?.capacity || 0,
    status: initialData?.status ?? 0,
  };

  const form = useForm<ZoneFormValues>({
    resolver: zodResolver(zoneFormSchema),
    values: defaultValues
  });

  const isLoading = form.formState.isSubmitting;

  async function onSubmit(values: ZoneFormValues) {
    try {
      const zoneData: CreateZoneDto = {
        name: values.name,
        description: values.description || '',
        capacity: values.capacity,
        status: values.status,
      };

      if (id === 'new') {
        await createZone(zoneData);
        toast.success('Tạo vùng chứa hàng thành công');
      } else {
        await updateZone(id, zoneData);
        toast.success('Cập nhật vùng chứa hàng thành công');
      }

      router.push('/dashboard/zone');
      router.refresh();
    } catch (error: any) {
      const message = typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';
      toast.error(message);
    }
  }

  return (
    <Card className='mx-auto w-full'>
      <CardHeader>
        <CardTitle className='text-2xl'>{pageTitle}</CardTitle>
      </CardHeader>
      <CardContent>
        <Form {...form}>
          <form onSubmit={form.handleSubmit(onSubmit)} className='space-y-8'>
            <div className='grid grid-cols-1 md:grid-cols-2 gap-6'>
              {/* Zone Name */}
              <FormField
                control={form.control}
                name='name'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Tên vùng</FormLabel>
                    <FormControl>
                      <Input placeholder='Nhập tên vùng' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />

              {/* Zone Status */}
              <FormField
                control={form.control}
                name='status'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Trạng thái</FormLabel>
                    <Select
                      disabled={isLoading}
                      onValueChange={field.onChange}
                      value={field.value.toString()}
                      defaultValue={field.value.toString()}
                    >
                      <FormControl>
                        <SelectTrigger>
                          <SelectValue placeholder="Chọn trạng thái" />
                        </SelectTrigger>
                      </FormControl>
                      <SelectContent>
                        <SelectItem value="0">Hoạt động</SelectItem>
                        <SelectItem value="1">Không hoạt động</SelectItem>
                      </SelectContent>
                    </Select>
                    <FormMessage />
                  </FormItem>
                )}
              />

              {/* Zone Capacity */}
              <FormField
                control={form.control}
                name='capacity'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Dung lượng</FormLabel>
                    <FormControl>
                      <Input 
                        type="number" 
                        placeholder='Nhập dung lượng' 
                        {...field} 
                        onChange={(e) => field.onChange(parseFloat(e.target.value) || 0)}
                      />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </div>

            {/* Description */}
            <FormField
              control={form.control}
              name='description'
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Mô tả</FormLabel>
                  <FormControl>
                    <Textarea 
                      placeholder='Nhập mô tả' 
                      {...field} 
                      value={field.value || ''}
                      className='resize-none'
                      rows={5}
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />

            <div className='flex justify-end gap-2'>
              <Button 
                type="button" 
                variant="outline" 
                onClick={() => router.back()}
                disabled={isLoading}
              >
                Hủy
              </Button>
              <Button type="submit" disabled={isLoading}>
                {id === 'new' ? 'Tạo mới' : 'Cập nhật'}
              </Button>
            </div>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
