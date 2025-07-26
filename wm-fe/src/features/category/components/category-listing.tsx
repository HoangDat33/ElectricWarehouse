"use client";
import { useEffect, useState } from 'react';
import { columns } from './category-tables/columns';
import { getCategory } from '@/services/category';
import { CategoryTable } from './category-tables';
import { Category } from '@/models/models';
import { useQueryState } from 'nuqs';
import { buildODataCategoriesQuery } from '@/lib/utils';

export default function CategoryListingPage() {
  const [totalItem, setTotalItem] = useState(0);
  const [categories, setCategories] = useState<Category[]>([]);
  const [search] = useQueryState('name');
  const [page] = useQueryState('page', { defaultValue: '1' });
  const [limit] = useQueryState('perPage', { defaultValue: '10' });
  const [status] = useQueryState('status');
  useEffect(() => {
    const fetchCategories = async () => {
      try {
        const queryString = buildODataCategoriesQuery({
          page: page ?? undefined,
          limit: limit ?? undefined,
          status: status ?? undefined,
          search: search ?? undefined,
        });
        const data = await getCategory(queryString);
        if (data) {
          setCategories(data);
          setTotalItem(data.length);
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
  }, [search, page, limit, status]);

  return (
    <CategoryTable
      data={categories || []}
      totalItems={totalItem}
      columns={columns}
    />
  );
}
