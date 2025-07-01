"use client";
import { useEffect, useState } from 'react';
import { columns } from './category-tables/columns';
import { getCategory } from '@/services/category';
import { CategoryTable } from './category-tables';
import { Category } from '@/models/models';

export default function CategoryListingPage() {
  const [totalItem, setTotalItem] = useState(0);
  const [categories, setCategories] = useState<Category[]>([]);

  useEffect(() => {
    const fetchCategories = async () => {
      try {
        const response = await getCategory();
        if (response.data.success && Array.isArray(response.data.data)) {
          setCategories(response.data.data);
          setTotalItem(response.data.data.length);
        } else {
          setCategories([]);
          setTotalItem(0);
        }
      } catch (error) {
        console.error("Lỗi khi tải danh mục:", error);
        setCategories([]);
        setTotalItem(0);
      }
    };
    fetchCategories();
  }, []);

  return (
    <CategoryTable
      data={categories}
      totalItems={totalItem}
      columns={columns}
    />
  );
}
