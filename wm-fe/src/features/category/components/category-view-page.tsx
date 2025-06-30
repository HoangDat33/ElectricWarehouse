'use client';

import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import CategoryForm from './category-form';
import { CategoryFormValues } from '@/lib/validations/category.schema';
import { getCategoryById } from '@/services/category';

type TCategoryViewPageProps = {
  categoryId: string;
};

// Hàm map dữ liệu từ API về ProductFormValues
function mapCategoryToFormValues(category: any): CategoryFormValues {
  return {
    name: category.name || '',
    description: category.description || '',
  };
}

export default function CategoryViewPage({ categoryId }: TCategoryViewPageProps) {
  const [category, setCategory] = useState<CategoryFormValues | null>(null);
  const [loading, setLoading] = useState(true);
  const router = useRouter();

  useEffect(() => {
    const fetchCategory = async () => {
      if (categoryId !== 'new' && !isNaN(Number(categoryId))) {
        try {
          const data = await getCategoryById(Number(categoryId));
          if (data && data.data) {
            const mappedData = mapCategoryToFormValues(data.data);
            setCategory(mappedData);
          }
        } catch (error) {
          console.error('Error fetching category:', error);
        } finally {
          setLoading(false);
        }
      } else if (categoryId !== 'new') {
        router.push('/not-found');
      } else {
        setLoading(false);
      }
    };
    fetchCategory();
  }, [categoryId]);

  const pageTitle = categoryId === 'new' ? 'Tạo mới danh mục sản phẩm' : 'Chỉnh sửa danh mục sản phẩm';

  if (loading) return <div>Đang tải...</div>;

  return <CategoryForm initialData={category || mapCategoryToFormValues({})} categoryId={Number(categoryId) || 0} pageTitle={pageTitle} />;
}
