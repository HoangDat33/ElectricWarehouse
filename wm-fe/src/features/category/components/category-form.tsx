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
import { Textarea } from '@/components/ui/textarea';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { type CategoryFormValues, categoryFormSchema } from '@/lib/validations';
import { useEffect } from 'react';
import { createCategory, deleteCategory, updateCategory } from '@/services/category';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';


export default function CategoryForm({
  initialData,
  pageTitle,
  categoryId
}: {
  initialData: CategoryFormValues | null;
  pageTitle: string;
  categoryId: string;
}) {
  const form = useForm<CategoryFormValues>({
    resolver: zodResolver(categoryFormSchema),
    values: {
      name: '',
      description: '',
    }
  });
  const router = useRouter();

  useEffect(() => {
    if (initialData) {
      form.reset(initialData);
    }
  }, [initialData]);

  async function onSubmit(data: CategoryFormValues) {
    try {
      if (categoryId !== 'new') {
        await updateCategory(categoryId, data.name, data.description);
        toast.success('Cập nhật danh mục sản phẩm thành công');
        router.push('/dashboard/category');
      } else {
        await createCategory(data.name, data.description);
        toast.success('Thêm danh mục sản phẩm thành công');
        router.push('/dashboard/category');
      }
    } catch (error: any) {
      const message = typeof error === 'string'
        ? error
        : error?.message || 'Có lỗi xảy ra';

      toast.error(message);
    }
  }

  const handleDeleteCategory = async () => {
    try {
      await deleteCategory(categoryId);
      toast.success('Xóa danh mục sản phẩm thành công');
      router.push('/dashboard/category');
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
                    <FormLabel>Tên thể loại</FormLabel>
                    <FormControl>
                      <Input placeholder='Nhập tên thể loại sản phẩm' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
            </div>
            <FormField
              control={form.control}
              name='description'
              render={({ field }) => (
                <FormItem>
                  <FormLabel>Mô tả thể loại sản phẩm</FormLabel>
                  <FormControl>
                    <Textarea
                      placeholder='Nhập mô tả thể loại sản phẩm'
                      className='resize-none'
                      {...field}
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
            <div className='flex justify-start gap-2'>
              <Button type='submit'>{categoryId !== 'new' ? 'Cập nhật' : 'Thêm'}</Button>
              {
                categoryId !== 'new' && (
                  <Button type='button' variant="destructive" onClick={handleDeleteCategory}>Xóa</Button>
                )
              }
            </div>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
