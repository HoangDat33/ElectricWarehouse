'use client';

import { Button } from '@/components/ui/button';
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card';
import {
  Form,
  FormControl,
  FormField,
  FormItem,
  FormLabel,
  FormMessage,
} from '@/components/ui/form';
import { Input } from '@/components/ui/input';
import { Combobox } from '@/components/ui/combobox';
import { Textarea } from '@/components/ui/textarea';
import { zodResolver } from '@hookform/resolvers/zod';
import { useForm } from 'react-hook-form';
import { type CategoryFormValues, categoryFormSchema } from '@/lib/validations';
import { useEffect, useState } from 'react';
import {
  createCategory,
  deleteCategory,
  getCategory,
  updateCategory,
} from '@/services/category';
import { toast } from 'sonner';
import { useRouter } from 'next/navigation';
import { Category } from '@/models/models';

export default function CategoryForm({
  initialData,
  pageTitle,
  categoryId,
}: {
  initialData: CategoryFormValues | null;
  pageTitle: string;
  categoryId: string;
}) {
  const [categories, setCategories] = useState<Category[]>([]);
  const form = useForm<CategoryFormValues>({
    resolver: zodResolver(categoryFormSchema),
    values: {
      name: '',
      description: '',
      parentId: '',
    },
  });
  const router = useRouter();

  useEffect(() => {
    if (initialData) {
      form.reset(initialData);
    }
  }, [initialData]);

  useEffect(() => {
    async function fetchCategories() {
      try {
        const response = await getCategory();
        const categoryData = response.data?.data || response.data || [];
        setCategories(Array.isArray(categoryData) ? categoryData : []);
      } catch (error) {
        toast.error('Không thể tải danh sách danh mục.');
        setCategories([]);
      }
    }
    fetchCategories();
  }, []);

  async function onSubmit(data: CategoryFormValues) {
    try {
      if (categoryId !== 'new') {
        await updateCategory(categoryId, { ...data });
        toast.success('Cập nhật danh mục thành công');
        router.push('/dashboard/category');
      } else {
        await createCategory(data.name, data.description, data.parentId);
        toast.success('Thêm danh mục thành công');
        router.push('/dashboard/category');
      }
    } catch (error: any) {
      const message =
        typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';

      toast.error(message);
    }
  }

  const handleDeleteCategory = async () => {
    try {
      await deleteCategory(categoryId);
      toast.success('Xóa danh mục thành công');
      router.push('/dashboard/category');
    } catch (error: any) {
      const message =
        typeof error === 'string' ? error : error?.message || 'Có lỗi xảy ra';

      toast.error(message);
    }
  };

  const categoryOptions = (Array.isArray(categories) ? categories : [])
    .filter((cat) => cat.id !== categoryId)
    .map((cat) => ({
      value: cat.id,
      label: cat.name,
    }));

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
                    <FormLabel>Tên danh mục</FormLabel>
                    <FormControl>
                      <Input placeholder='Nhập tên danh mục' {...field} />
                    </FormControl>
                    <FormMessage />
                  </FormItem>
                )}
              />
              <FormField
                control={form.control}
                name='parentId'
                render={({ field }) => (
                  <FormItem>
                    <FormLabel>Danh mục cha</FormLabel>
                    <FormControl>
                      <Combobox
                        options={categoryOptions}
                        {...field}
                        onChange={(value: string) => form.setValue('parentId', value)}
                        placeholder='Chọn danh mục cha'
                        searchPlaceholder='Tìm kiếm danh mục...'
                      />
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
                  <FormLabel>Mô tả</FormLabel>
                  <FormControl>
                    <Textarea
                      placeholder='Nhập mô tả cho danh mục'
                      className='resize-none'
                      {...field}
                    />
                  </FormControl>
                  <FormMessage />
                </FormItem>
              )}
            />
            <div className='flex justify-start gap-2'>
              <Button type='submit'>
                {categoryId !== 'new' ? 'Cập nhật' : 'Thêm'}
              </Button>
              {categoryId !== 'new' && (
                <Button
                  type='button'
                  variant='destructive'
                  onClick={handleDeleteCategory}
                >
                  Xóa
                </Button>
              )}
            </div>
          </form>
        </Form>
      </CardContent>
    </Card>
  );
}
